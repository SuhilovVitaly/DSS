using System.Collections.Immutable;
using System.Globalization;
using SkiaSharp;

namespace DeepSpaceSaga.Client.UI.Screens.Dialogue;

// Also compiled into DialogueEditor. All coordinates are in the beacon's 1400 x 800 space.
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

    private const float PortraitSize = 410;
    private const float PortraitSpace = 384;
    private enum Backdrop { Room, Illustration, Shaded }
    internal readonly record struct Answer(string Text, bool Disabled = false, bool Hovered = false);

    internal static float Scale(int w, int h) => Math.Min(1, Math.Min(w / (float)Width, h / (float)Height));
    internal static SKRect Screen(SKRect local, int w, int h)
    {
        float s = Scale(w, h), x = (w - Width * s) / 2, y = (h - Height * s) / 2;
        return new(x + local.Left * s, y + local.Top * s, x + local.Right * s, y + local.Bottom * s);
    }

    internal static SKRect Button(int index, int count) =>
        SKRect.Create(24, 718 - (count - 1 - index) * 66, 1352, 57);

    internal static Page Draw(SKCanvas canvas, int w, int h, string layout, SKBitmap? background,
        Actor speaker, Actor listener, string speech, int offset, ReadOnlySpan<Answer> answers,
        string? status = null, SKRect? source = null, string? reply = null)
    {
        using var restore = new SKAutoCanvasRestore(canvas);
        float scale = Scale(w, h);
        canvas.Translate((w - Width * scale) / 2, (h - Height * scale) / 2);
        canvas.Scale(scale);
        using var paint = new SKPaint { IsAntialias = true, Typeface = Bold, Color = Ink };
        canvas.DrawRect(0, 0, Width, Height, paint);
        Stroke(canvas, paint, Edge, 2);
        canvas.DrawRect(4, 4, Width - 8, Height - 8, paint);
        paint.Style = SKPaintStyle.Fill;
        float bottom = Button(0, answers.Length).Top - (status == null ? 19 : 45);
        var page = layout switch
        {
            "log" => Log(canvas, paint, background, speech, offset, bottom),
            "duo" when reply != null => Exchange(canvas, paint, background, speaker, listener, speech, reply, offset, bottom),
            _ => Scene(canvas, paint, layout, background, speaker, listener, speech, offset, source, bottom)
        };
        if (status != null) Label(canvas, paint, status, new(24, bottom, 1376, bottom + 44), 21, Gold);
        for (int i = 0; i < answers.Length; i++)
        {
            var answer = answers[i];
            var bounds = Button(i, answers.Length);
            bool accent = i == 0 && !answer.Disabled;
            using var path = Cut(bounds, 14);
            Shape(canvas, paint, path, accent ? answer.Hovered ? new(255, 211, 134) : Gold :
                answer.Hovered && !answer.Disabled ? new(53, 82, 99) : Steel, accent ? Gold : Edge);
            Label(canvas, paint, answer.Text, bounds, 29, answer.Disabled ? Edge : accent ? Ink : Paper);
        }
        return page with { Bubble = Screen(page.Bubble, w, h) };
    }

    private static Page Scene(SKCanvas canvas, SKPaint paint, string layout, SKBitmap? background,
        Actor speaker, Actor listener, string speech, int offset, SKRect? source, float bottom)
    {
        bool duo = layout == "duo", illustration = layout == "illustration" && speaker.Portrait != null;
        bool rightSpeaker = SpeakerOnRight(speaker, listener);
        float split = illustration && !rightSpeaker ? 688 : duo ? 740 : 806;
        using var left = new SKPath();
        if (duo || illustration)
            left.AddPoly([new(23, 55), new(56, 22), new(split, 22), new(split - 94, bottom), new(23, bottom)]);
        else
            left.AddPoly([new(23, 55), new(56, 22), new(1376, 22), new(1376, bottom - 34), new(1342, bottom), new(23, bottom)]);
        var leftActor = rightSpeaker ? listener : speaker;
        var rightActor = rightSpeaker ? speaker : listener;
        Panel(canvas, paint, left, background, source, illustration ? null : duo ? leftActor.Portrait : speaker.Portrait,
            !duo && !illustration && rightSpeaker,
            !illustration ? Backdrop.Room : rightSpeaker ? Backdrop.Illustration : Backdrop.Shaded);
        if (duo || illustration)
        {
            using var right = new SKPath();
            right.AddPoly([new(split + 14, 22), new(1376, 22), new(1376, bottom - 34), new(1342, bottom), new(split - 80, bottom)]);
            Panel(canvas, paint, right, background, source, duo ? rightActor.Portrait : null, true,
                !illustration ? Backdrop.Room : rightSpeaker ? Backdrop.Shaded : Backdrop.Illustration);
        }

        float x = illustration ? 778 : duo ? 449 : 520;
        float maxWidth = illustration ? 576 : duo ? 528 : 790;
        float y = illustration ? 46 : 90;
        float available = bottom - y - (illustration ? PortraitSpace : 94);
        var page = Bubble(canvas, paint, speech, offset, x, y, maxWidth, available, illustration,
            speaker.Portrait != null, reflect: illustration ? !rightSpeaker : rightSpeaker);
        if (illustration)
        {
            using var clip = new SKAutoCanvasRestore(canvas);
            canvas.ClipRect(new(rightSpeaker ? 771 : 27, 23, rightSpeaker ? 1373 : 629, bottom - 2));
            Portrait(canvas, paint, speaker.Portrait!, bottom, rightSpeaker);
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
        string speech, string reply, int offset, float bottom)
    {
        using var left = new SKPath();
        using var right = new SKPath();
        left.AddPoly([new(23, 55), new(56, 22), new(736, 22), new(648, bottom), new(23, bottom)]);
        right.AddPoly([new(750, 22), new(1376, 22), new(1376, bottom - 34), new(1342, bottom), new(662, bottom)]);
        Panel(canvas, paint, left, background, null, null, false, Backdrop.Room);
        Panel(canvas, paint, right, background, null, null, true, Backdrop.Room);

        Page Speak(Actor actor, string text, bool second, SKPath panel)
        {
            float x = second ? 754 : 62;
            var page = Bubble(canvas, paint, text, offset, x, 48, second ? 589 : 620, Math.Max(96, bottom - 48 - PortraitSpace), true, true, second ? 1 : -1);
            if (actor.Portrait != null)
            {
                using var clip = new SKAutoCanvasRestore(canvas);
                canvas.ClipPath(panel, antialias: true);
                Portrait(canvas, paint, actor.Portrait, bottom, second);
            }
            Caption(canvas, paint, actor.Caption, bottom, second, true);
            return page;
        }
        bool rightSpeaker = SpeakerOnRight(speaker, listener);
        var a = Speak(speaker, speech, rightSpeaker, rightSpeaker ? right : left);
        var b = Speak(listener, reply, !rightSpeaker, rightSpeaker ? left : right);
        // The two bubbles scroll together. Keep the shorter line visible when the other overflows.
        int remaining = Math.Max(a.Lines.Length - a.Count, b.Lines.Length - b.Count);
        var combined = a.Lines.AddRange(b.Lines);
        return new(combined, Math.Max(a.Offset, b.Offset), combined.Length - Math.Max(0, remaining), new(62, 48, 1343, bottom));
    }

    private static void Panel(SKCanvas canvas, SKPaint paint, SKPath panel, SKBitmap? room,
        SKRect? source, SKBitmap? portrait, bool right, Backdrop backdrop)
    {
        using (new SKAutoCanvasRestore(canvas))
        {
            canvas.ClipPath(panel, antialias: true);
            var bounds = panel.Bounds;
            if (room != null)
            {
                var area = source ?? SKRect.Create(room.Width, room.Height);
                var crop = area.AspectFit(bounds.Size);
                canvas.DrawBitmap(room, crop, bounds);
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
            if (portrait != null)
            {
                Portrait(canvas, paint, portrait, bounds.Bottom, right);
            }
        }
        Stroke(canvas, paint, Paper, 3);
        canvas.DrawPath(panel, paint);
        paint.Style = SKPaintStyle.Fill;
    }

    private static void Portrait(SKCanvas canvas, SKPaint paint, SKBitmap image, float bottom, bool mirror)
    {
        float center = mirror ? Width - 298 : 298;
        using var save = new SKAutoCanvasRestore(canvas);
        if (mirror) canvas.Scale(-1, 1, center, bottom);
        float factor = PortraitSize / Math.Max(image.Width, image.Height);
        float width = image.Width * factor, height = image.Height * factor;
        // Some speakers are painted on a complete rectangular background instead of a transparent bust.
        if (image.GetPixel(0, 0).Alpha > 240 && image.GetPixel(image.Width - 1, 0).Alpha > 240)
        {
            var bounds = SKRect.Create(center - width / 2, bottom - height, width, height);
            using var inset = Cut(bounds, 18);
            canvas.ClipPath(inset, antialias: true);
            canvas.DrawBitmap(image, bounds);
            Stroke(canvas, paint, Paper, 5);
            canvas.DrawPath(inset, paint);
            paint.Style = SKPaintStyle.Fill;
            return;
        }
        canvas.DrawBitmap(image, SKRect.Create(center - width / 2, bottom - height + PortraitSize - PortraitSpace, width, height));
    }

    private static Page Bubble(SKCanvas canvas, SKPaint paint, string text, int offset, float x, float y,
        float width, float available, bool below, bool tail, int side = 0, bool reflect = false)
    {
        ImmutableArray<string> lines;
        int count;
        for (paint.TextSize = below ? 28 : 32; ; paint.TextSize -= 2)
        {
            lines = Wrap(text, width - 54, paint);
            count = Math.Max(1, (int)((available - 48) / paint.FontSpacing));
            if (lines.Length <= count || paint.TextSize <= (below ? 20 : 22)) break;
        }
        offset = Math.Clamp(offset, 0, Math.Max(0, lines.Length - count));
        int shown = Math.Min(count, lines.Length);
        float right = x + Math.Clamp(lines.Max(line => paint.MeasureText(line)) + 54, 190, width);
        float bottom = y + 48 + shown * paint.FontSpacing;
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
        if (tail && !below)
        {
            float mouth = Math.Min(310, bottom + 100);
            float baseY = Math.Min(280, bottom - 38);
            path.LineTo(x + 18, bottom);
            path.LineTo(x, bottom - 18);
            path.LineTo(x, baseY + 16);
            path.LineTo(x - (x < 500 ? 51 : 90), mouth);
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
            canvas.DrawText(lines[offset + i], x + 27, y + 23 - paint.FontMetrics.Ascent + i * paint.FontSpacing, paint);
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
        if (paint.MeasureText(text) > max) paint.TextSize = Math.Max(17, size * max / paint.MeasureText(text));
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
