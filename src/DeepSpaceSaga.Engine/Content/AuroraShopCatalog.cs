using System.Collections.Immutable;
using System.Text.Json;
using DeepSpaceSaga.Engine.Scenario;

namespace DeepSpaceSaga.Engine.Content;

internal sealed record LightHull(string Id, string Name, int HoldKg, int Cabins, ImmutableArray<string> EquipmentSlots,
    ImmutableArray<string> DroneSlots, int SpeedMps, int Efficiency, int TankKg, int HullMax, int BonusHoldKg, int BonusTankKg);
internal sealed record StoreItem(string Id, string Category, int Price, int Stock, string NameKey, string? LayoutId = null, double? RadiusKm = null);
internal sealed record AuroraShopCatalog(int BuyerInterval, long DailyWage, ImmutableArray<StoreItem> Offers)
{
    internal static bool IsEquipment(string category) =>
        category is "cabin" or "hold" or "tank" or "trap" or "scanner" or "equipment" or "platform";

    internal LightHull Hull { get; private set; } = null!;

    internal static AuroraShopCatalog? Read(ScenarioContent scope)
    {
        T ReadFile<T>(string? name) where T : class => name == null ? throw new ScenarioException("Incomplete store.") :
            JsonSerializer.Deserialize<T>(File.ReadAllText(ScenarioContent.Resolve(scope.Root, name, "shop")), ScenarioContent.Options)
            ?? throw new ScenarioException("Missing store data.");
        if (scope.Manifest.Shop == null && scope.Manifest.LightCarrier == null) return null;
        var store = ReadFile<AuroraShopCatalog>(scope.Manifest.Shop);
        var hull = ReadFile<LightHull>(scope.Manifest.LightCarrier);
        if (store == null || store.Offers.IsDefaultOrEmpty ||
            !store.Offers.Any(i => i is { Id: "wreck", Category: "scanner", RadiusKm: > 0 and <= 50 }))
            throw new ScenarioException("Invalid wreck scanner profile.");
        if (hull is not
            {
                Id: "ship.aurora-light", HoldKg: 2000, Cabins: 2, EquipmentSlots.Length: 2, DroneSlots.Length: 2,
                SpeedMps: > 1000 and <= 10000, Efficiency: > 10, TankKg: >= 150, HullMax: > 0, BonusHoldKg: > 0, BonusTankKg: > 0
            } ||
            hull.EquipmentSlots.Concat(hull.DroneSlots).Distinct().Count() != 4 || store.DailyWage <= 0 || store.BuyerInterval < 1 ||
            store.Offers.IsDefaultOrEmpty || store.Offers.Any(i => i == null || i.Stock < 0 || (i.Category == "drone") != !string.IsNullOrWhiteSpace(i.LayoutId) || i.Price <= 0 ||
                string.IsNullOrWhiteSpace(i.Id) || string.IsNullOrWhiteSpace(i.NameKey) || !scope.English.ContainsKey(i.NameKey) || !scope.Russian.ContainsKey(i.NameKey)) ||
            store.Offers.DistinctBy(i => i.Id).Count() != store.Offers.Length ||
            store.Offers.Count(i => i.Category == "hull") != 1 ||
            !store.Offers.Any(i => i.Id == "hull" && i.Category == "hull" && i.Price % 10 == 0) ||
            !store.Offers.Any(i => i.Id == "wreck" && i.Category == "scanner") ||
            !store.Offers.Any(i => i.Id == "fuel" && i.Category == "fuel") ||
            !store.Offers.Any(i => i.Id == "food" && i.Category == "food"))
            throw new ScenarioException("Invalid Aurora store.");
        var layouts = new HashSet<string>(StringComparer.Ordinal);
        foreach (var item in store.Offers)
        {
            bool valid = item.Category switch
            {
                "drone" => layouts.Add(item.LayoutId!),
                "hull" or "fuel" or "food" => item.Id == item.Category,
                "hire" => item.Id == "pilot",
                _ => IsEquipment(item.Category)
            };
            if (!valid) throw new ScenarioException($"Invalid Aurora store item '{item.Id}' in {scope.Manifest.Shop}.");
        }
        store.Hull = hull;
        return store;
    }
}
