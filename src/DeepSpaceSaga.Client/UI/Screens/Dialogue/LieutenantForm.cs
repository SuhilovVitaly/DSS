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
    private readonly bool[] _overflow = new bool[3];
    private int _field, _face, _job;
    private SKBitmap? _portrait;
    private string? _error;
    private ConfirmLieutenantCommand? _command;
    private Task<DemoCampaignResponse>? _pending;
    private bool _accepted;
    internal bool RetryPending => _pending == null && _command != null;
    internal readonly ChapterStoragePrompt Storage = new();
    internal bool Busy => _pending != null || _accepted;
    internal bool Waiting => _pending != null || _command != null;
    internal string FirstName => _fields[0];
    internal string LastName => _fields[1];
    internal string? Error => _error;
    private string? _invalidField;
    internal string? ErrorText => _error == null ? null :
        _error == "Invalid" && _invalidField != null
            ? Localization.Get("Aurora.Alpha.helm." + _invalidField)
                .Replace("{min}", options.MinAge.ToString()).Replace("{max}", options.MaxAge.ToString())
            : Localization.Get("Aurora.Form." + _error);

    private LieutenantProfile? Invalid(int field)
    {
        _field = field;
        _error = "Invalid";
        _invalidField = field switch { 0 => "first", 1 => "last", _ => "age" };
        _replaceDefault[field] = true;
        return null;
    }

    public void Dispose() => _portrait?.Dispose();

    internal void Insert(string? value)
    {
        if (Busy || Waiting || _field > 2 || string.IsNullOrEmpty(value)) return;
        string current = _replaceDefault[_field] ? "" : _fields[_field];
        if (value.Any(char.IsControl) || value.Length + current.Length > (_field == 2 ? options.MaxAge.ToString().Length : 32))
        {
            _overflow[_field] = true;
            Invalid(_field);
            _replaceDefault[_field] = false;
            return;
        }
        _overflow[_field] = false;
        _fields[_field] = current + value;
        _replaceDefault[_field] = false;
        _error = null;
    }

    internal LieutenantProfile? Validate()
    {
        int rejected = Array.IndexOf(_overflow, true);
        if (rejected >= 0) return Invalid(rejected);
        for (int i = 0; i < 2; i++)
            if (!_fields[i].All(c => char.IsLetter(c) || c is ' ' or '-' or '\'' or '’') ||
                !System.Text.RegularExpressions.Regex.IsMatch(_fields[i].Trim(' '),
                @"\A[A-Za-zÀ-ÖØ-öø-ɏЀ-ӿ]+(?:[- '’][A-Za-zÀ-ÖØ-öø-ɏЀ-ӿ]+)*\z"))
            return Invalid(i);
        if (!int.TryParse(_fields[2], out int age) || age < options.MinAge || age > options.MaxAge)
            return Invalid(2);
        _error = null;
        return new(FirstName.Trim(), LastName.Trim(), age, options.Portraits[_face], (FleetSpecialty)_job);
    }

    internal void Poll()
    {
        if (_pending is not { IsCompleted: true } done) return;
        _pending = null;
        if (GameSessionHandle.NeedsCheckpointRetry(done)) { _ = done.Exception; _error = "Retry"; return; }
        _accepted = done.Result.Applied;
        _invalidField = null;
        _error = _accepted ? null : "Invalid";
        _command = null;
    }

    internal void Submit(string instance, long dialogueRevision, long revision,
        Func<ConfirmLieutenantCommand, Task<DemoCampaignResponse>> send)
    {
        if (Busy) return;
        if (_command == null)
        {
            if (Validate() is not { } profile) return;
            _command = new(Guid.NewGuid().ToString("N"), revision, instance, dialogueRevision, profile);
        }
        _error = null;
        Storage.Reset();
        _pending = send(_command);
    }

    internal bool KeyDown(Key key)
    {
        if (Busy) return false;
        if (key == Key.Enter) return true;
        if (Waiting) return false;
        if (key == Key.Tab) _field = (_field + 1) % 5;
        if (key == Key.Backspace && _field < 3)
        {
            _overflow[_field] = false;
            _error = null;
            if (_fields[_field].Length > 0) _fields[_field] = _fields[_field][..^1];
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
        TabletopStyle.Label(canvas, SKRect.Create(w / 2f - 490, h / 2f - 231, 980, 32),
            Localization.Get("Aurora.Alpha.helm.role"), MenuStyle.TextStatus);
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
                Busy || Waiting ? ButtonState.Disabled : _field == i ? ButtonState.Hovered : ButtonState.Normal);
        }
        if (ErrorText is { } error)
            TabletopStyle.Label(canvas, SKRect.Create(w / 2f - 490, h / 2f + 139, 980, 34), error, MenuStyle.TextStatus);
        GenericButtonTypeA.Draw(canvas, DialogueLayout.Choice(1, w, h), L(_command != null && !Busy ? "Retry" : "Submit"),
            Busy ? ButtonState.Disabled : ButtonState.Normal);
    }
}
