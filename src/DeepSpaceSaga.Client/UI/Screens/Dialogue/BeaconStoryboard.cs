using System.Collections.Immutable;
using DeepSpaceSaga.Client.Portraits.Packed;
using DeepSpaceSaga.Client.UI.Controls;
using DeepSpaceSaga.Contracts;
using SkiaSharp;

namespace DeepSpaceSaga.Client.UI.Screens.Dialogue;

/// <summary>The authored shots of the beacon encounter, in 1400 × 800 panel coordinates.</summary>
internal sealed class BeaconStoryboard : IDisposable
{
    private const float DialogueTextSize = 32;
    private static readonly SKColor Ink = new(11, 23, 33), Steel = new(29, 49, 63),
        Paper = new(244, 229, 204), Gold = new(239, 185, 93), Edge = new(145, 161, 169);
    private readonly SKBitmap _bridge = Load("Background/Tetrarch-Comic/bridge.png");
    private readonly SKBitmap _scanner = Load("Background/Tetrarch-Comic/scanner.png");
    private readonly SKBitmap _astrid = Load("W10/Whole/Astrid_Lind/IVORYFLIGHT/portrait/indifference.png");
    private readonly SKBitmap _vera = Load("W10/Whole/Vera_Lisova/IVORYFLIGHT/portrait/fear.png");

    public static bool IsProbeConversation(string node) => node is "probe-greeting" or "probe-reply" or "probe-question";

    public static bool AppliesTo(DialogueState state) =>
        state.DialogueDefinitionId == "dialogue.demo-opening-ambush" &&
        (state.CurrentNodeId == "captain" ? state.Choices.Length is 1 or 2 :
            (state.CurrentNodeId is "engineer" or "scanner" || IsProbeConversation(state.CurrentNodeId)) && state.Choices.Length == 1);

    private static SKBitmap Load(string asset) =>
        ContentImages.Decode(AppContext.BaseDirectory, "Images/Persons/" + asset)
        ?? throw new InvalidDataException($"Missing beacon storyboard asset: {asset}");

    private static float Scale(int width, int height) =>
        Math.Min(1, Math.Min(width / DialogueLayout.PanelWidth, height / DialogueLayout.PanelHeight));

    // Keep all three rows above the alarm button from the previous shot.
    private static SKRect LocalButton(string node, int index = 0) => node != "captain" ? new(23, 720, 1376, 776)
        : index == 0 ? new(23, 548, 1376, 597) : new(23, 660, 1376, 709);
    private static readonly SKRect LeaveButton = new(23, 604, 1376, 653);
    public static SKRect MenuButton(int width, int height) => ToScreen(LeaveButton, width, height);
    public static SKRect Button(string node, int width, int height, int index = 0) => ToScreen(LocalButton(node, index), width, height);

    private static SKRect ToScreen(SKRect rect, int width, int height)
    {
        float scale = Scale(width, height);
        float x = (width - DialogueLayout.PanelWidth * scale) / 2;
        float y = (height - DialogueLayout.PanelHeight * scale) / 2;
        return new(x + rect.Left * scale, y + rect.Top * scale, x + rect.Right * scale, y + rect.Bottom * scale);
    }

    public void Draw(SKCanvas canvas, int width, int height, DialogueState state, SKBitmap? captainPortrait,
        ImmutableArray<CrewMemberSnapshot> crew, string speech, string action,
        ButtonState buttonState, ButtonState menuState, string? error,
        ButtonState nextState = ButtonState.Normal, string? captainName = null)
    {
        string node = state.CurrentNodeId;
        bool scanner = node == "scanner";
        bool announcement = node == "captain";
        bool probes = IsProbeConversation(node);
        bool pair = scanner || probes;
        bool captainSpeaking = state.SpeakerRole == "Captain";
        bool rightSpeaking = scanner || captainSpeaking;
        float scale = Scale(width, height);
        using var restore = new SKAutoCanvasRestore(canvas);
        canvas.Translate((width - DialogueLayout.PanelWidth * scale) / 2, (height - DialogueLayout.PanelHeight * scale) / 2);
        canvas.Scale(scale);
        using var paint = new SKPaint { IsAntialias = true, Typeface = MenuStyle.TypefaceBold };
        paint.Color = Ink;
        float panelHeight = announcement ? 730 : 800;
        canvas.DrawRect(0, 0, 1400, panelHeight, paint);
        paint.Color = Edge;
        paint.Style = SKPaintStyle.Stroke;
        paint.StrokeWidth = 2;
        canvas.DrawRect(4, 4, 1392, panelHeight - 8, paint);
        paint.Style = SKPaintStyle.Fill;

        using var left = new SKPath();
        float sceneBottom = announcement ? 533 : 677;
        float split = probes ? (rightSpeaking ? 460 : 996) : 602;
        left.AddPoly(pair
            ? [new(23,55), new(56,22), new(split,22), new(split-93,677), new(23,677)]
            : [new(23,55), new(56,22), new(1376,22), new(1376,sceneBottom-34), new(1342,sceneBottom), new(23,sceneBottom)]);
        DrawPanel(canvas, left, _bridge, announcement ? captainPortrait : _astrid, announcement, paint);
        Caption(canvas, paint, new(Localization.Get("Demo.Opening.Bridge")), 65, 43, 21, false, false);
        if (pair)
        {
            using var right = new SKPath();
            right.AddPoly([new(split+13,22), new(1376,22), new(1376,643), new(1342,677), new(split-80,677)]);
            DrawPanel(canvas, right, scanner ? _scanner : _bridge, scanner ? _vera : captainPortrait, true, paint);
            if (scanner)
                Caption(canvas, paint, new(Localization.Get("Demo.Opening.ScannerRoom")), 640, 43, 21, false, false);
            var rightCaption = scanner ? DialogueCrewCaption.For("Vera Lisova", "Scanner", crew)
                : DialogueCrewCaption.For(captainName, "Captain", crew);
            Caption(canvas, paint, rightCaption, 1366, 625, 26, true, rightSpeaking);
        }
        if (announcement)
            Caption(canvas, paint, DialogueCrewCaption.For(state.SpeakerDisplayName ?? "Captain", "Captain", crew),
                1366, sceneBottom - 47, 27, true, true);
        else
            Caption(canvas, paint, DialogueCrewCaption.For("Astrid Lind", "Engineer", crew), 34, 625, 26, false, !rightSpeaking);
        float speechLeft = announcement ? 92 : scanner ? 620 : probes ? (rightSpeaking ? split + 26 : 450) : 518;
        float speechRight = rightSpeaking ? 985 : probes ? split - 105 : 1308;
        Bubble(canvas, paint, speech, rightSpeaking, scanner, speechLeft, speechRight);
        if (scanner && error is null)
            CenterText(canvas, paint, Localization.Get("Demo.Opening.YourOrder"), new(23,678,1376,718), 24, Paper);

        DrawButton(canvas, paint, LocalButton(node), action, buttonState, scanner || announcement);
        if (announcement)
        {
            DrawButton(canvas, paint, LeaveButton, Localization.Get("Demo.Opening.LeaveToMenu"), menuState, false);
            if (state.Choices.Length > 1)
                DrawButton(canvas, paint, LocalButton(node, 1), Localization.Get(state.Choices[1].TextKey), nextState, false);
        }
        if (error is not null)
        {
            float y = sceneBottom;
            CenterText(canvas, paint, error, new(23,y,1376,LocalButton(node).Top), 19, Gold);
        }
    }

    private static void DrawButton(SKCanvas canvas, SKPaint paint, SKRect button, string label, ButtonState state, bool accent)
    {
        var fill = state switch
        {
            ButtonState.Disabled => Steel,
            ButtonState.Hovered => accent ? new SKColor(255, 211, 134) : new SKColor(53, 82, 99),
            _ => accent ? Gold : Steel
        };
        using var buttonPath = Cut(button, 14);
        Shape(canvas, paint, buttonPath, fill, accent ? Gold : Edge);
        CenterText(canvas, paint, label, button, DialogueTextSize, state == ButtonState.Disabled ? Edge : accent ? Ink : Paper);
    }

    private static void DrawPanel(SKCanvas canvas, SKPath panel, SKBitmap room, SKBitmap? portrait, bool right, SKPaint paint)
    {
        using (new SKAutoCanvasRestore(canvas))
        {
            canvas.ClipPath(panel, antialias: true);
            var bounds = panel.Bounds;
            var crop = SKRect.Create(room.Width, room.Height).AspectFit(bounds.Size);
            canvas.DrawBitmap(room, crop, bounds);
            var bust = SKRect.Create(right ? 820 : -16, 82, 624, 624);
            if (right) canvas.Scale(-1, 1, bust.MidX, bust.MidY);
            if (portrait is not null) canvas.DrawBitmap(portrait, bust);
        }
        paint.Color = Paper;
        paint.Style = SKPaintStyle.Stroke;
        paint.StrokeWidth = 3;
        canvas.DrawPath(panel, paint);
        paint.Style = SKPaintStyle.Fill;
    }

    private static void Bubble(SKCanvas canvas, SKPaint paint, string speech, bool right, bool scanner,
        float availableLeft, float availableRight)
    {
        const float y = 107, padding = 30;
        paint.TextSize = DialogueTextSize;
        var lines = ControlText.Wrap(speech, availableRight - availableLeft - 2 * padding, paint);
        float width = MathF.Ceiling(lines.Max(line => paint.MeasureText(line))) + 2 * padding;
        float x = right ? availableRight - width : availableLeft;
        float baseline = y + 25 - paint.FontMetrics.Ascent;
        float bottom = baseline + (lines.Length - 1) * paint.FontSpacing + paint.FontMetrics.Descent + 25;

        // Trace from the speaker-facing edge so the same outline works on either side.
        SKPoint Point(float inset, float row) => new(right ? availableRight - inset : x + inset, row);
        SKPoint mouth = right ? new(1052, scanner ? 343 : 334) : new(376, 315);
        bool cornerTail = mouth.Y >= bottom;
        float tailY = Math.Clamp(mouth.Y, y + 36, bottom - 36);
        SKPoint tailBase = cornerTail ? Point(18, bottom - 18) : Point(0, tailY);
        const float mouthGap = 54;
        float gapFraction = mouthGap / SKPoint.Distance(mouth, tailBase);
        var tip = new SKPoint(mouth.X + (tailBase.X - mouth.X) * gapFraction,
            mouth.Y + (tailBase.Y - mouth.Y) * gapFraction);
        using var bubble = new SKPath();
        bubble.MoveTo(Point(20, y));
        bubble.LineTo(Point(width - 20, y));
        bubble.LineTo(Point(width, y + 20));
        bubble.LineTo(Point(width, bottom - 18));
        bubble.LineTo(Point(width - 18, bottom));
        if (cornerTail)
        {
            bubble.LineTo(Point(36, bottom));
            bubble.LineTo(tip);
            bubble.LineTo(Point(0, bottom - 36));
        }
        else
        {
            bubble.LineTo(Point(18, bottom));
            bubble.LineTo(Point(0, bottom - 18));
            bubble.LineTo(Point(0, tailY + 14));
            bubble.LineTo(tip);
            bubble.LineTo(Point(0, tailY - 14));
        }
        bubble.LineTo(Point(0, y + 20));
        bubble.Close();
        Shape(canvas, paint, bubble, Paper, Ink);
        paint.Color = Ink;
        foreach (string line in lines)
        {
            canvas.DrawText(line, x + padding, baseline, paint);
            baseline += paint.FontSpacing;
        }
    }

    private static void Caption(SKCanvas canvas, SKPaint paint, DialogueCrewCaption caption, float anchor, float y,
        float size, bool alignRight, bool active)
    {
        paint.TextSize = size;
        string text = caption.Fit(alignRight ? 700 : 445, paint);
        float w = paint.MeasureText(text) + 44;
        var rect = SKRect.Create(alignRight ? anchor - w : anchor, y, w, size + 17);
        using var path = Cut(rect, 8);
        Shape(canvas, paint, path, Steel, active ? Gold : Edge);
        CenterText(canvas, paint, text, rect, size, Paper);
    }

    private static SKPath Cut(SKRect r, float cut)
    {
        var path = new SKPath();
        path.AddPoly([new(r.Left+cut,r.Top), new(r.Right-cut,r.Top), new(r.Right,r.Top+cut),
            new(r.Right-cut,r.Bottom), new(r.Left,r.Bottom), new(r.Left,r.Top+cut)]);
        return path;
    }

    private static void Shape(SKCanvas canvas, SKPaint paint, SKPath path, SKColor fill, SKColor outline)
    {
        paint.Color = fill;
        canvas.DrawPath(path, paint);
        paint.Color = outline;
        paint.Style = SKPaintStyle.Stroke;
        paint.StrokeWidth = 3;
        canvas.DrawPath(path, paint);
        paint.Style = SKPaintStyle.Fill;
    }

    private static void CenterText(SKCanvas canvas, SKPaint paint, string text, SKRect rect, float size, SKColor color)
    {
        paint.TextSize = size;
        paint.Color = color;
        var metrics = paint.FontMetrics;
        canvas.DrawText(text, rect.MidX - paint.MeasureText(text) / 2, rect.MidY - (metrics.Ascent + metrics.Descent) / 2, paint);
    }

    public void Dispose()
    {
        _bridge.Dispose();
        _scanner.Dispose();
        _astrid.Dispose();
        _vera.Dispose();
    }
}
