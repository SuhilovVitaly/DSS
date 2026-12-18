namespace DeepSpaceSaga.Contracts;

/// <summary>Portable portrait references shared by scenario generation and dialogue presentation.</summary>
public static class CharacterPortraits
{
    public const string FemaleFolder = "Images/Persons/W4/Portraits";
    public const string MaleFolder = "Images/Persons/M4/Portraits";
    public const string DefaultFemale = FemaleFolder + "/CHR-20260915-102436-A2570C.png";
    public const string DefaultMale = MaleFolder + "/CHR-20260915-105947-6DC202.png";
    public const string PlayerCaptain = "Images/Persons/M11/Whole/Marek_Havel/IVORYFLIGHT/portrait/indifference.png";
    public const string LegacyCaptain = "Images/Persons/W10/Whole/Marek_Havel/IVORYFLIGHT/portrait/indifference.png";

    public static string ResolvePlayerCaptain(string? portrait) =>
        portrait is null || string.Equals(portrait.Replace('\\', '/'), DefaultMale, StringComparison.OrdinalIgnoreCase)
            ? PlayerCaptain : portrait;
}
