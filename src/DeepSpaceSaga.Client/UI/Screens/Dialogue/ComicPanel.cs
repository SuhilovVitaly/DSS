using System.Collections.Immutable;
using System.Globalization;
using SkiaSharp;

namespace DeepSpaceSaga.Client.UI.Screens.Dialogue;

// Shared with DialogueEditor. Anchor and scale always use the one-answer frame.
internal static class ComicPanel
{
    internal const int Width = 1400, Height = 800;
    private static readonly SKColor Ink = new(11, 23, 33), Steel = new(29, 49, 63),
        Paper = new(244, 229, 204), Gold = new(239, 185, 93), Edge = new(145, 161, 169);
    private static readonly SKTypeface Bold = SKTypeface.FromFamilyName("Verdana", SKFontStyle.Bold) ?? SKTypeface.Default;
    internal readonly record struct Page(ImmutableArray<string> Lines, int Offset, int Count, SKRect Bubble);
    internal readonly record struct Actor(SKBitmap? Portrait, string? Caption, string? Role = null, string? Id = null);

    internal static bool OnRight(string? role) => role is "Captain" or "Player" or "Neutral";
    internal static bool SpeakerOnRight(Actor speaker, Actor listener)
    {
        if (speaker.Role == "Captain" || listener.Role == "Captain") return speaker.Role == "Captain";
        if (OnRight(speaker.Role) != OnRight(listener.Role) || listener.Role == null) return OnRight(speaker.Role);
        // If neither actor commands the ship, keep the same order through a reverse shot.
        return string.CompareOrdinal(speaker.Id ?? speaker.Role, listener.Id ?? listener.Role) > 0;
    }

    // Reserve space for overhead text separately from the zoom of the registered W10/M10 bust.
    private const float PortraitSpace = 518, MinPortraitSpace = 384, OverheadTop = 38;
    private const float BustSize = 552 * 1.2f, CloseupSpace = PortraitSpace * 1.2f;
    private static float SizeFor(float space) => BustSize * Math.Min(1, space / PortraitSpace);
    private enum Backdrop { Room, Illustration, Shaded }
    internal readonly record struct Answer(string Text, bool Disabled = false, bool Hovered = false);

    internal static float Scale(int w, int h) => Math.Min(1, Math.Min(w / (float)Width, h / (float)Height));
    internal static SKRect Screen(SKRect local, int w, int h)
    {
        float s = Scale(w, h), x = (w - Width * s) / 2, y = (h - Height * s) / 2;
        return new(x + local.Left * s, y + local.Top * s, x + local.Right * s, y + local.Bottom * s);
    }

    private const int FirstButtonY = 718, RowStep = 66, ButtonHeight = 57;
    internal static int HeightFor(int rows) => Height + Math.Max(0, rows - 1) * RowStep;

    // Only the space below the original frame is available for growth.
    private static float SpaceBelow(int w, int h)
    {
        float scale = Scale(w, h);
        return scale > 0 ? Math.Max(0, (h / scale - Height) / 2) : 0;
    }

    internal static int RowCapacity(int w, int h) => Math.Max(3, 1 + (int)(SpaceBelow(w, h) / RowStep));
    internal static float PanelHeight(int w, int h, int rows) => Math.Min(HeightFor(rows), Height + SpaceBelow(w, h));

    internal static SKRect Button(int index, int count, float panelHeight = float.PositiveInfinity)
    {
        if (panelHeight >= HeightFor(count))
            return SKRect.Create(24, FirstButtonY + index * RowStep, 1352, ButtonHeight);

        // Short viewports retain the complete scene. Compact only the answer strip.
        const float gap = 5;
        float height = Math.Min(ButtonHeight, (panelHeight - FirstButtonY - 10 - (count - 1) * gap) / count);
        return SKRect.Create(24, FirstButtonY + index * (height + gap), 1352, height);
    }

    internal static SKRect ScreenButton(int index, int rows, int w, int h) =>
        Screen(Button(index, rows, PanelHeight(w, h, rows)), w, h);

    internal static Page Draw(SKCanvas canvas, int w, int h, string layout, SKBitmap? background,
        Actor speaker, Actor listener, string speech, int offset, ReadOnlySpan<Answer> answers,
        string? status = null, SKRect? source = null, string? reply = null, bool preview = false, string? backgroundId = null)
    {
        using var restore = new SKAutoCanvasRestore(canvas);
        float panelHeight = preview ? HeightFor(answers.Length) : PanelHeight(w, h, answers.Length);
        if (!preview)
        {
            float scale = Scale(w, h);
            canvas.Translate((w - Width * scale) / 2, (h - Height * scale) / 2);
            canvas.Scale(scale);
        }
        using var paint = new SKPaint { IsAntialias = true, Typeface = Bold, Color = Ink };
        canvas.DrawRect(0, 0, Width, panelHeight, paint);
        Stroke(canvas, paint, Edge, 2);
        canvas.DrawRect(4, 4, Width - 8, panelHeight - 8, paint);
        paint.Style = SKPaintStyle.Fill;
        const float bottom = FirstButtonY - 19;
        var page = layout switch
        {
            "log" => Log(canvas, paint, background, speech, offset, bottom),
            "duo" when reply != null => Exchange(canvas, paint, background, speaker, listener, speech, reply, offset, bottom, backgroundId),
            _ => Scene(canvas, paint, layout, background, speaker, listener, speech, offset, source, bottom, backgroundId)
        };
        if (status != null) Label(canvas, paint, status, new(24, bottom, 1376, FirstButtonY), 14, Gold);
        for (int i = 0; i < answers.Length; i++)
        {
            var answer = answers[i];
            var bounds = Button(i, answers.Length, panelHeight);
            bool accent = i == 0 && !answer.Disabled;
            using var path = Cut(bounds, Math.Min(14, bounds.Height / 3));
            Shape(canvas, paint, path, accent ? answer.Hovered ? new(255, 211, 134) : Gold :
                answer.Hovered && !answer.Disabled ? new(53, 82, 99) : Steel, accent ? Gold : Edge);
            Label(canvas, paint, answer.Text, bounds, Math.Min(29, bounds.Height * .72f), answer.Disabled ? Edge : accent ? Ink : Paper);
        }
        return preview ? page : page with { Bubble = Screen(page.Bubble, w, h) };
    }

    private static Page Scene(SKCanvas canvas, SKPaint paint, string layout, SKBitmap? background,
        Actor speaker, Actor listener, string speech, int offset, SKRect? source, float bottom, string? backgroundId)
    {
        bool duo = layout == "duo", illustration = layout == "illustration" && speaker.Portrait != null;
        bool rightSpeaker = SpeakerOnRight(speaker, listener);
        float split = illustration && !rightSpeaker ? 688 : duo ? 740 : 806;
        using var left = new SKPath();
        bool sharedFrame = duo && backgroundId == "asset:cell" && source == null;
        bool splitFrame = (duo && !sharedFrame) || illustration;
        if (splitFrame)
            left.AddPoly([new(23, 55), new(56, 22), new(split, 22), new(split - 94, bottom), new(23, bottom)]);
        else
            left.AddPoly([new(23, 55), new(56, 22), new(1376, 22), new(1376, bottom - 34), new(1342, bottom), new(23, bottom)]);
        var room = illustration || source != null ? null : RoomBounds(background, backgroundId, bottom, CloseupSpace);
        var leftActor = rightSpeaker ? listener : speaker;
        var rightActor = rightSpeaker ? speaker : listener;
        Panel(canvas, paint, left, background, source, illustration ? null : duo ? leftActor.Portrait : speaker.Portrait,
            !duo && !illustration && rightSpeaker,
            !illustration ? Backdrop.Room : rightSpeaker ? Backdrop.Illustration : Backdrop.Shaded, room,
            sharedFrame ? rightActor.Portrait : null);
        if (splitFrame)
        {
            using var right = new SKPath();
            right.AddPoly([new(split + 14, 22), new(1376, 22), new(1376, bottom - 34), new(1342, bottom), new(split - 80, bottom)]);
            Panel(canvas, paint, right, background, source, duo ? rightActor.Portrait : null, true,
                !illustration ? Backdrop.Room : rightSpeaker ? Backdrop.Shaded : Backdrop.Illustration, room);
        }

        float x = illustration ? 778 : duo ? 449 : 520;
        float maxWidth = illustration ? 576 : duo ? 528 : 790;
        float y = illustration ? OverheadTop : 90;
        float available = bottom - y - (illustration ? PortraitSpace : 94);
        var bubble = MeasureBubble(paint, speech, offset, x, y, maxWidth, available, illustration);
        var page = DrawBubble(canvas, paint, bubble, speaker.Portrait != null, reflect: illustration ? !rightSpeaker : rightSpeaker);
        if (illustration)
        {
            using var clip = new SKAutoCanvasRestore(canvas);
            canvas.ClipRect(new(rightSpeaker ? 771 : 27, 23, rightSpeaker ? 1373 : 629, bottom - 2));
            Portrait(canvas, paint, speaker.Portrait!, bottom, rightSpeaker, Math.Min(PortraitSpace, bottom - page.Bubble.Bottom));
        }
        Caption(canvas, paint, speaker.Caption, bottom, rightSpeaker, true);
        if (duo) Caption(canvas, paint, listener.Caption, bottom, !rightSpeaker, false);
        return page;
    }

    private static Page Log(SKCanvas canvas, SKPaint paint, SKBitmap? background, string speech, int offset, float bottom)
    {
        var rect = new SKRect(23, 22, 1376, bottom);
        using var outline = Cut(rect, 26);
        Panel(canvas, paint, outline, background, null, null, false, Backdrop.Room);
        using var save = new SKAutoCanvasRestore(canvas);
        canvas.ClipPath(outline, antialias: true);
        using var shade = SKShader.CreateLinearGradient(new(26, 0), new(1360, 0),
            [Ink.WithAlpha(248), Ink.WithAlpha(231), Ink.WithAlpha(18)], [0, .58f, 1], SKShaderTileMode.Clamp);
        using var veil = new SKPaint { Shader = shade };
        canvas.DrawRect(rect, veil);
        string[] fields = speech.ReplaceLineEndings("\n").Split('\n', 3);
        paint.Color = Gold;
        paint.TextSize = 44;
        if (paint.MeasureText(fields[0]) > 1100) paint.TextSize *= 1100 / paint.MeasureText(fields[0]);
        canvas.DrawText(fields[0], 76, 107, paint);
        paint.TextSize = 25;
        paint.Color = Paper;
        string timestamp = fields.ElementAtOrDefault(1) ?? "";
        if (paint.MeasureText(timestamp) > 1100) paint.TextSize *= 1100 / paint.MeasureText(timestamp);
        canvas.DrawText(timestamp, 78, 156, paint);
        paint.Color = Gold;
        canvas.DrawRect(78, 186, 92, 5, paint);
        paint.Color = Edge;
        canvas.DrawRect(178, 188, 654, 1, paint);

        var area = new SKRect(78, 222, 842, bottom - 38);
        string body = fields.ElementAtOrDefault(2) ?? "";
        ImmutableArray<string> lines;
        int count;
        for (paint.TextSize = 27; ; paint.TextSize--)
        {
            lines = Wrap(body.Replace("\n", "\n\n", StringComparison.Ordinal), area.Width, paint);
            count = Math.Max(1, (int)(area.Height / paint.FontSpacing));
            if (lines.Length <= count || paint.TextSize <= 21) break;
        }
        offset = Math.Clamp(offset, 0, Math.Max(0, lines.Length - count));
        paint.Color = Paper;
        for (int i = 0; i < count && i + offset < lines.Length; i++)
            canvas.DrawText(lines[i + offset], area.Left, area.Top - paint.FontMetrics.Ascent + i * paint.FontSpacing, paint);
        if (offset > 0) Marker(canvas, paint, area.Right, area.Top - 15, 8);
        if (offset + count < lines.Length) Marker(canvas, paint, area.Right, bottom - 16, -8);
        return new(lines, offset, count, area);
    }

    private static Page Exchange(SKCanvas canvas, SKPaint paint, SKBitmap? background, Actor speaker, Actor listener,
        string speech, string reply, int offset, float bottom, string? backgroundId)
    {
        using var left = new SKPath();
        using var right = new SKPath();
        left.AddPoly([new(23, 55), new(56, 22), new(736, 22), new(648, bottom), new(23, bottom)]);
        right.AddPoly([new(750, 22), new(1376, 22), new(1376, bottom - 34), new(1342, bottom), new(662, bottom)]);
        BubbleLayout Measure(string text, bool second) =>
            MeasureBubble(paint, text, offset, second ? 754 : 62, OverheadTop, second ? 589 : 620,
                bottom - OverheadTop - PortraitSpace, true);

        bool rightSpeaker = SpeakerOnRight(speaker, listener);
        var first = Measure(speech, rightSpeaker);
        var response = Measure(reply, !rightSpeaker);
        // Both portraits and the camera use the space left by the taller bubble.
        float space = Math.Min(PortraitSpace, bottom - Math.Max(first.Page.Bubble.Bottom, response.Page.Bubble.Bottom));
        var room = RoomBounds(background, backgroundId, bottom, space);
        Panel(canvas, paint, left, background, null, null, false, Backdrop.Room, room);
        Panel(canvas, paint, right, background, null, null, true, Backdrop.Room, room);
        var a = DrawBubble(canvas, paint, first, true, rightSpeaker ? 1 : -1);
        var b = DrawBubble(canvas, paint, response, true, rightSpeaker ? -1 : 1);
        void DrawActor(Actor actor, bool second)
        {
            if (actor.Portrait != null)
            {
                using var clip = new SKAutoCanvasRestore(canvas);
                canvas.ClipPath(second ? right : left, antialias: true);
                Portrait(canvas, paint, actor.Portrait, bottom, second, space);
            }
            Caption(canvas, paint, actor.Caption, bottom, second, true);
        }
        DrawActor(speaker, rightSpeaker);
        DrawActor(listener, !rightSpeaker);
        // The two bubbles scroll together. Keep the shorter line visible when the other overflows.
        int remaining = Math.Max(a.Lines.Length - a.Count, b.Lines.Length - b.Count);
        var combined = a.Lines.AddRange(b.Lines);
        return new(combined, Math.Max(a.Offset, b.Offset), combined.Length - Math.Max(0, remaining), new(62, OverheadTop, 1343, bottom));
    }

    // Dialogue art must keep the floor and wall/floor seam out of frame.
    // Measure both the horizon and the last usable row from the top of the source.
    private static SKRect? RoomBounds(SKBitmap? image, string? id, float bottom, float space)
    {
        if (image == null) return null;
        var (horizon, lowerLimit) = id switch
        {
            "asset:cell" => (324f / 887, 1f),
            "asset:bridge" => (392f / 800, 614f / 800),
            "asset:office" => (350f / 941, 826f / 941),
            "asset:shuttle" => (300f / 941, 1f),
            _ => (0f, 1f)
        };
        if (horizon == 0) return null;

        // W10/M10 eyes sit around 29% down the registered square, before clipping the lower margin.
        float eyes = bottom - space + .29f * SizeFor(space);
        var scene = new SKRect(23, 22, 1376, bottom);
        // Cover the frame on both sides of the horizon without stretching or tiling the room.
        float height = Math.Max(scene.Width * image.Height / image.Width,
            Math.Max((eyes - scene.Top) / horizon, (bottom - eyes) / (lowerLimit - horizon)));
        float width = height * image.Width / image.Height;
        // Frame the office from the right so the bright desk lamp stays behind the left portrait.
        float left = scene.MidX - width / 2;
        if (id == "asset:office") left = Math.Max(scene.Right - width, left - 90);
        return SKRect.Create(left, eyes - height * horizon, width, height);
    }

    private static void Panel(SKCanvas canvas, SKPaint paint, SKPath panel, SKBitmap? room,
        SKRect? source, SKBitmap? portrait, bool right, Backdrop backdrop, SKRect? roomBounds = null, SKBitmap? secondPortrait = null)
    {
        using (new SKAutoCanvasRestore(canvas))
        {
            canvas.ClipPath(panel, antialias: true);
            var bounds = panel.Bounds;
            if (room != null)
            {
                var area = source ?? SKRect.Create(room.Width, room.Height);
                if (roomBounds is { } panorama) canvas.DrawBitmap(room, panorama);
                else canvas.DrawBitmap(room, area.AspectFit(bounds.Size), bounds);
                if (backdrop == Backdrop.Illustration)
                {
                    // Preserve the whole establishing shot, including objects at both edges.
                    paint.Color = Ink.WithAlpha(205);
                    canvas.DrawRect(bounds, paint);
                    var window = new SKRect(bounds.Left + (right ? 90 : 4), bounds.Top, bounds.Right - (right ? 4 : 90), bounds.Bottom).AspectFit(area.Size);
                    canvas.DrawBitmap(room, area, window);
                    Stroke(canvas, paint, Paper, 2);
                    canvas.DrawRect(window, paint);
                    paint.Style = SKPaintStyle.Fill;
                }
                else if (right || backdrop == Backdrop.Shaded)
                {
                    paint.Color = Ink.WithAlpha(backdrop == Backdrop.Shaded ? (byte)207 : (byte)80);
                    canvas.DrawRect(bounds, paint);
                }
            }
            if (portrait != null) Portrait(canvas, paint, portrait, bounds.Bottom, right);
            if (secondPortrait != null) Portrait(canvas, paint, secondPortrait, bounds.Bottom, true);
        }
        Stroke(canvas, paint, Paper, 3);
        canvas.DrawPath(panel, paint);
        paint.Style = SKPaintStyle.Fill;
    }

    private static void Portrait(SKCanvas canvas, SKPaint paint, SKBitmap image, float bottom, bool mirror, float space = CloseupSpace)
    {
        float center = mirror ? Width - 274 : 274;
        using var save = new SKAutoCanvasRestore(canvas);
        if (mirror) canvas.Scale(-1, 1, center, bottom);
        // Opaque illustrations stay in their own inset, clear of the central speech bubble.
        bool insetImage = image.GetPixel(0, 0).Alpha > 240 && image.GetPixel(image.Width - 1, 0).Alpha > 240;
        float size = insetImage ? Math.Min(410, space) : SizeFor(space);
        float factor = size / Math.Max(image.Width, image.Height);
        float width = image.Width * factor, height = image.Height * factor;
        float bleed = insetImage ? 0 : height * (1 - space / size);
        var bounds = SKRect.Create(center - width / 2, bottom - height + bleed, width, height);
        if (insetImage)
        {
            using var inset = Cut(bounds, 18);
            canvas.ClipPath(inset, antialias: true);
            canvas.DrawBitmap(image, bounds);
            Stroke(canvas, paint, Paper, 5);
            canvas.DrawPath(inset, paint);
            paint.Style = SKPaintStyle.Fill;
            return;
        }
        canvas.DrawBitmap(image, bounds);
    }

    private readonly record struct BubbleLayout(Page Page, float FontSize, bool Below)
    {
        internal static float Padding(bool below) => below ? 32 : 48;
    }

    private static BubbleLayout MeasureBubble(SKPaint paint, string text, int offset, float x, float y,
        float width, float available, bool below)
    {
        ImmutableArray<string> lines;
        int count;
        float padding = BubbleLayout.Padding(below);
        for (paint.TextSize = below ? 28 : 32; ; paint.TextSize -= 2)
        {
            lines = Wrap(text, width - 54, paint);
            // At minimum type size, let long overhead text use part of the bust area before scrolling.
            if (below && paint.TextSize == 20) available += PortraitSpace - MinPortraitSpace;
            count = Math.Max(1, (int)((available - padding) / paint.FontSpacing));
            if (lines.Length <= count || paint.TextSize <= (below ? 20 : 22)) break;
        }
        offset = Math.Clamp(offset, 0, Math.Max(0, lines.Length - count));
        int shown = Math.Min(count, lines.Length);
        float right = x + Math.Clamp(lines.Max(line => paint.MeasureText(line)) + 54, 190, width);
        float bottom = y + padding + shown * paint.FontSpacing;
        return new(new(lines, offset, count, new(x, y, right, bottom)), paint.TextSize, below);
    }

    private static Page DrawBubble(SKCanvas canvas, SKPaint paint, BubbleLayout layout, bool tail,
        int side = 0, bool reflect = false)
    {
        var (page, fontSize, below) = layout;
        var (lines, offset, count, bounds) = page;
        paint.TextSize = fontSize;
        float padding = BubbleLayout.Padding(below);
        int shown = Math.Min(count, lines.Length);
        float x = bounds.Left, y = bounds.Top, right = bounds.Right, bottom = bounds.Bottom;
        using var path = new SKPath();
        path.MoveTo(x + 19, y);
        path.LineTo(right - 19, y);
        path.LineTo(right, y + 19);
        path.LineTo(right, bottom - 19);
        path.LineTo(right - 19, bottom);
        if (tail && below)
        {
            float anchor = side < 0 ? Math.Min(right - 60, x + 420) : x + 110;
            path.LineTo(anchor + 28, bottom);
            path.LineTo(anchor + (side < 0 ? -52 : 52), bottom + 78);
            path.LineTo(anchor - 18, bottom);
        }
        // Short lines point down from the lower edge. A side tail here would cross the enlarged face.
        if (tail && !below && bottom < 290)
        {
            path.LineTo(x + 72, bottom);
            path.LineTo(430, bottom + 86);
            path.LineTo(x + 30, bottom);
            path.LineTo(x + 19, bottom);
            path.LineTo(x, bottom - 19);
        }
        else if (tail && !below)
        {
            float mouth = Math.Min(350, bottom + 60);
            float baseY = Math.Min(280, bottom - 38);
            path.LineTo(x + 18, bottom);
            path.LineTo(x, bottom - 18);
            path.LineTo(x, baseY + 16);
            path.LineTo(430, mouth);
            path.LineTo(x, baseY - 16);
        }
        else
        {
            path.LineTo(x + 19, bottom);
            path.LineTo(x, bottom - 19);
        }
        path.LineTo(x, y + 19);
        path.Close();
        if (reflect)
        {
            path.Transform(SKMatrix.CreateScale(-1, 1, Width / 2f, 0));
            (x, right) = (Width - right, Width - x);
        }
        Shape(canvas, paint, path, Paper, Ink);
        paint.Color = Ink;
        for (int i = 0; i < shown; i++)
            canvas.DrawText(lines[offset + i], x + 27, y + padding / 2 - 1 - paint.FontMetrics.Ascent + i * paint.FontSpacing, paint);
        if (offset > 0) Marker(canvas, paint, right - 34, y + 10, 8);
        if (offset + shown < lines.Length) Marker(canvas, paint, right - 34, bottom - 10, -8);
        return new(lines, offset, count, new(x, y, right, bottom));
    }

    private static void Marker(SKCanvas canvas, SKPaint paint, float x, float y, float dy)
    {
        using var marker = new SKPath();
        marker.AddPoly([new(x, y), new(x - 8, y + dy), new(x + 8, y + dy)]);
        canvas.DrawPath(marker, paint);
    }

    private static ImmutableArray<string> Wrap(string text, float width, SKPaint paint)
    {
        var lines = ImmutableArray.CreateBuilder<string>();
        foreach (string paragraph in text.ReplaceLineEndings("\n").Split('\n'))
        {
            string line = "";
            foreach (string word in paragraph.Split(' ', StringSplitOptions.RemoveEmptyEntries))
            {
                string next = line.Length == 0 ? word : line + " " + word;
                if (paint.MeasureText(next) <= width) { line = next; continue; }
                if (line.Length > 0) lines.Add(line);
                line = word;
                if (paint.MeasureText(word) <= width) continue;
                line = "";
                var elements = StringInfo.GetTextElementEnumerator(word);
                while (elements.MoveNext())
                {
                    string part = elements.GetTextElement();
                    if (paint.MeasureText(line + part) > width) { lines.Add(line); line = ""; }
                    line += part;
                }
            }
            lines.Add(line);
        }
        return lines.ToImmutable();
    }

    private static void Caption(SKCanvas canvas, SKPaint paint, string? text, float bottom, bool right, bool active)
    {
        if (string.IsNullOrWhiteSpace(text)) return;
        paint.TextSize = 25;
        float width = Math.Min(556, paint.MeasureText(text) + 44);
        var bounds = SKRect.Create(right ? 1364 - width : 35, bottom - 55, width, 43);
        using var path = Cut(bounds, 8);
        Shape(canvas, paint, path, Steel, active ? Gold : Edge);
        Label(canvas, paint, text, bounds, 25, Paper);
    }

    private static void Label(SKCanvas canvas, SKPaint paint, string text, SKRect rect, float size, SKColor color)
    {
        paint.TextSize = size;
        float max = rect.Width - 36;
        if (paint.MeasureText(text) > max) paint.TextSize = Math.Max(Math.Min(size, 17), size * max / paint.MeasureText(text));
        if (paint.MeasureText(text) > max)
        {
            int n = (int)paint.BreakText(text, max - paint.MeasureText("…"));
            if (n > 0 && char.IsHighSurrogate(text[n - 1])) n--;
            text = text[..n] + "…";
        }
        paint.Color = color;
        var fm = paint.FontMetrics;
        canvas.DrawText(text, rect.MidX - paint.MeasureText(text) / 2, rect.MidY - (fm.Ascent + fm.Descent) / 2, paint);
    }

    private static SKPath Cut(SKRect r, float cut)
    {
        var path = new SKPath();
        path.AddPoly([new(r.Left+cut,r.Top), new(r.Right-cut,r.Top), new(r.Right,r.Top+cut),
            new(r.Right-cut,r.Bottom), new(r.Left,r.Bottom), new(r.Left,r.Top+cut)]);
        return path;
    }

    private static void Stroke(SKCanvas canvas, SKPaint paint, SKColor color, float width)
    {
        paint.Style = SKPaintStyle.Stroke;
        paint.StrokeWidth = width;
        paint.Color = color;
    }

    private static void Shape(SKCanvas canvas, SKPaint paint, SKPath path, SKColor fill, SKColor outline)
    {
        paint.Color = fill;
        canvas.DrawPath(path, paint);
        Stroke(canvas, paint, outline, 3);
        canvas.DrawPath(path, paint);
        paint.Style = SKPaintStyle.Fill;
    }
}
