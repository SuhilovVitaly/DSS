using System.Collections.Immutable;
using DeepSpaceSaga.Client.UI.Controls;
using DeepSpaceSaga.Contracts;
using SkiaSharp;

namespace DeepSpaceSaga.Client.UI.Screens.Dialogue;

internal readonly record struct DialogueCrewCaption(string? Name, string? Duty = null)
{
    public string? Text => Duty is null ? Name : Name is null ? Duty : $"{Name} — {Duty}";

    public string Fit(float width, SKPaint paint)
    {
        if (Name is null || Duty is null) return ControlText.Ellipsize(Text ?? "", width, paint);
        string suffix = " — " + Duty;
        string name = ControlText.Ellipsize(Name, width - paint.MeasureText(suffix), paint);
        return name.Length == 0 ? Duty : name + suffix;
    }

    public static DialogueCrewCaption For(string? name, string role, ImmutableArray<CrewMemberSnapshot> roster)
    {
        if (string.IsNullOrWhiteSpace(name)) return default;
        if (role == "Prisoner") return new(name);
        var member = roster.IsDefaultOrEmpty || role == "Dock Operator" ? null :
            roster.FirstOrDefault(m => m.DisplayName == name);
        string duty = role switch
        {
            "Captain" => "Captain",
            "Dock Operator" => "DockOperator",
            _ when member?.DialogueDuty is { } assigned => assigned,
            // Older saves can predate the crew's authored duty.
            _ when name == "Astrid Lind" => "Navigator",
            _ when name == "Vera Lisova" => "Scanner",
            "Scanner" or "Sensor Operator" => "Scanner",
            _ => member?.Role?.ToString() ?? role
        };
        string key = "Dialogue.Duty." + duty;
        string title = Localization.Get(key);
        if (title == key) return new(name);
        string displayName = name switch
        {
            "Astrid Lind" => Localization.Get("Dialogue.Name.Astrid"),
            "Vera Lisova" => Localization.Get("Dialogue.Name.Vera"),
            "Dunkan Su" => Localization.Get("Dialogue.Name.Dunkan"),
            _ => name
        };
        return name == role ? new(null, title) : new(displayName, title);
    }
}
