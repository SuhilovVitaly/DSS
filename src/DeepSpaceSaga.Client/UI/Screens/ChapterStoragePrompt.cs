using DeepSpaceSaga.Client.UI.Controls;
using DeepSpaceSaga.Engine.LocalClient;
using SkiaSharp;

namespace DeepSpaceSaga.Client.UI.Screens;

internal sealed class ChapterStoragePrompt
{
    private SKRect _back, _leave;
    private bool _shown, _leaving;
    internal bool Confirming { get; private set; }

    internal static bool Failed(GameSessionHandle? owner) =>
        owner?.Connection is IFailedChapterExit { HasFailedChapterWrite: true };

    internal void Back()
    {
        if (_leaving) return;
        Confirming = false;
        _shown = false;
    }

    internal void Reset()
    {
        _leaving = false;
        Back();
    }

    internal ScreenEvent Click(float x, float y, bool failed, Action retry)
    {
        if (!_shown || _leaving) return ScreenEvent.None;
        if (_back.Contains(x, y))
        {
            bool submit = !Confirming;
            Back();
            if (submit) retry();
        }
        else if (failed && _leave.Contains(x, y))
        {
            _shown = false;
            if (Confirming)
            {
                _leaving = true;
                return ScreenEvent.DiscardFailedChapter;
            }
            Confirming = true;
        }
        return ScreenEvent.None;
    }

    internal void Draw(SKCanvas canvas, int width, int height, string kind, bool failed, bool pending)
    {
        static string Text(string key) => Localization.Get("Aurora.Alpha.storage." + key);
        _shown = false;
        if (!failed) Confirming = false;
        var panel = SKRect.Create(width / 2f - 370, height / 2f - 128, 740, Confirming ? 314 : 256);
        TabletopStyle.Panel(canvas, panel);
        using var paint = new SKPaint
        {
            TextAlign = SKTextAlign.Center,
            Typeface = XenonStyle.FooterLeftText.Typeface,
            IsAntialias = true,
            Color = TabletopStyle.Ink,
            TextSize = 19
        };
        if (pending || _leaving)
        {
            canvas.DrawText(Text(pending ? "pending" : "leave"), panel.MidX, panel.MidY, paint);
            return;
        }
        paint.Color = TabletopStyle.Danger;
        canvas.DrawText(Text(failed ? kind : "unknown"), panel.MidX, panel.Top + 49, paint);
        if (failed)
        {
            paint.Color = TabletopStyle.Ink;
            string message = Text(Confirming ? "discard" : "failed");
            int split = message.LastIndexOf(' ', message.Length / 2);
            if (split <= 0) split = message.Length;
            canvas.DrawText(message[..split], panel.MidX, panel.Top + 92, paint);
            canvas.DrawText(message[split..].Trim(), panel.MidX, panel.Top + 121, paint);
        }
        _back = SKRect.Create(panel.Left + 30, panel.Top + (Confirming ? 226 : 160), 328, 58);
        _leave = SKRect.Create(panel.MidX + 12, _back.Top, 328, 58);
        GenericButtonTypeA.Draw(canvas, _back, Text(Confirming ? "cancel" : "retry"), ButtonState.Normal, primary: true);
        if (failed) GenericButtonTypeA.Draw(canvas, _leave, Text(Confirming ? "confirm" : "leave"), ButtonState.Normal);
        _shown = true;
    }
}
