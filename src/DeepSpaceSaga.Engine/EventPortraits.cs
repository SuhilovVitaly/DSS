using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Rng;

namespace DeepSpaceSaga.Engine;

/// <summary>One deterministic deck per sex and encounter. Never draw crew or named story actors.</summary>
internal sealed class EventPortraits(ulong seed)
{
    private static readonly string[] Women =
    [
        "Tamar_Levin", "Lucia_Benitez", "Zora_Markovic", "Signe_Holm", "Chiara_Serra",
        "Ines_Roux", "Anke_Weber", "Maeve_Hart", "Nao_Takeda", "Livia_Nunes"
    ];
    private static readonly string[] Men = ["Victor_Rocha", "Jonas_Falk"];
    private readonly Dictionary<CrewGender, Queue<string>> _decks = [];

    internal static string PathFor(CrewGender gender, string person)
    {
        string edition = gender switch
        {
            CrewGender.Female => "W11",
            CrewGender.Male => "M11",
            _ => throw new ArgumentOutOfRangeException(nameof(gender))
        };
        return $"Images/Persons/{edition}/Whole/{person}/ONYXWING/portrait/indifference.png";
    }

    internal static bool Includes(CrewGender gender, string? path) =>
        (gender == CrewGender.Female ? Women : Men).Any(id => path == PathFor(gender, id));

    internal (string Name, string Portrait) Draw(CrewGender gender)
    {
        if (!_decks.TryGetValue(gender, out var deck))
        {
            var order = (gender == CrewGender.Female ? Women : Men).ToArray();
            var stream = RngStreamSeedDerivation.DeriveStreamSeed(seed, "event-portraits/v1/" + gender);
            RngStreamNames.CreateDeterministicRandom(stream).Shuffle(order);
            _decks[gender] = deck = new Queue<string>(order);
        }
        var id = deck.Dequeue();
        deck.Enqueue(id);
        return (id.Replace('_', ' '), PathFor(gender, id));
    }
}
