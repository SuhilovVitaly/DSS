using DeepSpaceSaga.Client.UI.Controls;
using DeepSpaceSaga.Client.UI.Portraits;
using DeepSpaceSaga.Contracts;
using Silk.NET.Input;
using SkiaSharp;

namespace DeepSpaceSaga.Client.UI.Screens.Dialogue;

internal sealed class LieutenantForm(LieutenantCatalog options) : IDisposable
{
    private readonly string[] _fields = [LieutenantProfile.DefaultFirstName, LieutenantProfile.DefaultLastName,
        LieutenantProfile.DefaultAge.ToString(System.Globalization.CultureInfo.InvariantCulture)];
    private readonly bool[] _replaceDefault = [true, true, true];
    private int _field, _face, _job;
    private SKBitmap? _portrait;
    private string? _error;
    private ConfirmLieutenantCommand? _command;
    private Task<DemoCampaignResponse>? _pending;
    internal bool Busy => _pending != null;
    internal bool Waiting => Busy || _command != null;
    internal string FirstName => _fields[0];
    internal string LastName => _fields[1];
    internal string? Error => _error;

    public void Dispose() => _portrait?.Dispose();

    internal void Insert(string? value)
    {
        if (Waiting || _field > 2 || string.IsNullOrEmpty(value)) return;
        string current = _replaceDefault[_field] ? "" : _fields[_field];
        if (value.Any(char.IsControl) || value.Length + current.Length > (_field == 2 ? 2 : 32))
        { _error = "Invalid"; return; }
        _fields[_field] = current + value;
        _replaceDefault[_field] = false;
        _error = null;
    }

    internal LieutenantProfile? Validate()
    {
        for (int i = 0; i < 2; i++)
            if (!System.Text.RegularExpressions.Regex.IsMatch(_fields[i].Trim(' '),
                @"\A[A-Za-zÀ-ÖØ-öø-ɏЀ-ӿ]+(?:[- '’][A-Za-zÀ-ÖØ-öø-ɏЀ-ӿ]+)*\z"))
            { _field = i; _error = "Invalid"; return null; }
        if (!int.TryParse(_fields[2], out int age) || age < options.MinAge || age > options.MaxAge)
        { _field = 2; _error = "Invalid"; return null; }
        _error = null;
        return new(FirstName.Trim(), LastName.Trim(), age, options.Portraits[_face], (FleetSpecialty)_job);
    }

    internal void Poll()
    {
        if (_pending is not { IsCompleted: true } done) return;
        _pending = null;
        if (GameSessionHandle.NeedsCheckpointRetry(done)) { _ = done.Exception; _error = "Retry"; return; }
        _error = done.Result.Applied ? null : "Invalid";
        _command = null;
    }

    internal void Submit(GameSessionHandle? session, DialogueState state, long revision)
    {
        if (Busy || session == null || Validate() is not { } profile) return;
        _command ??= new(Guid.NewGuid().ToString("N"), revision, state.InstanceId, state.Revision, profile);
        _pending = session.ExecuteDemoCampaignAsync(_command).AsTask();
    }

    internal bool KeyDown(Key key)
    {
        if (Busy) return false;
        if (key == Key.Enter) return true;
        if (Waiting) return false;
        if (key == Key.Tab) _field = (_field + 1) % 5;
        if (key == Key.Backspace && _field < 3 && _fields[_field].Length > 0)
        {
            _fields[_field] = _fields[_field][..^1];
            _replaceDefault[_field] = false;
        }
        if (key is Key.Left or Key.Right) Cycle(key == Key.Left ? -1 : 1);
        return false;
    }

    private void Cycle(int offset)
    {
        if (_field == 3)
        {
            _face = (_face + options.Portraits.Length + offset) % options.Portraits.Length;
            _portrait?.Dispose();
            _portrait = null;
        }
        if (_field == 4) _job = (_job + 3 + offset) % 3;
    }

    private static SKRect Field(int i, int w, int h) => SKRect.Create(w / 2f - 100, h / 2f - 184 + i * 68, 510, 46);
    internal bool Click(float x, float y, int w, int h)
    {
        if (Busy) return false;
        if (DialogueLayout.Choice(1, w, h).Contains(x, y)) return true;
        if (Waiting) return false;
        for (int i = 0; i < 5; i++)
            if (Field(i, w, h).Contains(x, y))
            {
                _field = i;
                Cycle(x < Field(i, w, h).MidX ? -1 : 1);
            }
        return false;
    }

    internal void Draw(SKCanvas canvas, int w, int h, string line)
    {
        string L(string key) => Localization.Get("Aurora.Form." + key);
        TabletopStyle.Panel(canvas, DialogueLayout.Panel(w, h));
        TabletopStyle.Label(canvas, SKRect.Create(w / 2f - 490, h / 2f - 292, 980, 58), line, MenuStyle.TextButton);
        var slot = SKRect.Create(w / 2f - 440, h / 2f - 195, 300, 300);
        TabletopStyle.Field(canvas, slot);
        string path = options.Portraits[_face];
        _portrait ??= DialoguePortraitComposer.Compose(path, DialoguePortraitComposer.SexFor(path), "preview");
        if (_portrait != null) canvas.DrawBitmap(_portrait, slot.AspectFit(new(_portrait.Width, _portrait.Height)));
        string[] labels = [L("First"), L("Last"), L("Age") + $" ({options.MinAge}–{options.MaxAge})", L("Portrait"), L("Job")];
        for (int i = 0; i < 5; i++)
        {
            var bounds = Field(i, w, h);
            string value = i < 3 ? _fields[i] + (_field == i ? "│" : "") :
                "‹   " + (i == 3 ? $"{_face + 1} / {options.Portraits.Length}" : L(((FleetSpecialty)_job).ToString())) + "   ›";
            string label = labels[i] + "   " + value;
            GenericButtonTypeA.Draw(canvas, bounds, ControlText.Ellipsize(label, bounds.Width - 30, MenuStyle.TextButton),
                Busy ? ButtonState.Disabled : _field == i ? ButtonState.Hovered : ButtonState.Normal);
        }
        if (_error != null)
            TabletopStyle.Label(canvas, SKRect.Create(w / 2f - 490, h / 2f + 154, 980, 35), L(_error), MenuStyle.TextStatus);
        GenericButtonTypeA.Draw(canvas, DialogueLayout.Choice(1, w, h), L(_command != null && !Busy ? "Retry" : "Submit"),
            Busy ? ButtonState.Disabled : ButtonState.Normal);
    }
}
