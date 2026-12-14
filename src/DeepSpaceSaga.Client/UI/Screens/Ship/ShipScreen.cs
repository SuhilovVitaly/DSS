using DeepSpaceSaga.Client.UI.Controls;
using DeepSpaceSaga.Client.UI.Demo;
using DeepSpaceSaga.Client.UI.Screens.TacticalBattle;
using DeepSpaceSaga.Client.UI.Screens;
using DeepSpaceSaga.Contracts;
using Silk.NET.Input;
using SkiaSharp;

namespace DeepSpaceSaga.Client.UI.Screens.Ship;

/// <summary>
/// Ship overlay (ТЗ DB/Documentation/02-FirstRelease/Screens/Ship.md). Renders the authoritative
/// carrier surface, the persistent wing and the between-battle rearm controls. The screen selects
/// one drone and one quantity, previews the magazine/hold transition and confirms through the
/// injected rearm transport; the local display is updated only from the authoritative response,
/// never optimistically. Closes via the × button, Escape, or a click outside the panel. Pause-on-
/// open/resume-on-close is handled generically by SkiaWindow's PushModalAsync/PopModalAsync — this
/// screen has no speed/pause logic of its own.
/// </summary>
public sealed partial class ShipScreen : IScreen
{
    private ShipViewModel _model;
    private readonly Func<CarrierOperationsSnapshot?>? _carrier;
    private readonly Func<DemoCampaignSnapshot?>? _campaign;
    private readonly Func<DemoCampaignCommand, CancellationToken, ValueTask<DemoCampaignResponse>>? _service;
    private StationRepairSnapshot? _repairState;
    private long? _serviceRevision;
    internal Task? PendingService;
    internal string ServiceStatus { get; private set; } = "";
    internal string CampaignSummary => CampaignRoundtripPresentation.Summary(_campaign?.Invoke()?.Company?.Roundtrip);
    private readonly Func<RearmDroneRequest, CancellationToken, ValueTask<CarrierCommandResponse>>? _rearm;
    private readonly Func<string> _commandId;
    private readonly ShipRearmController _controller = new();
    private ShipViewModel.DroneRow[] _drones;
    private int _torpedoStock;
    private int _revision;
    private int _selectedRow = -1;
    private int _quantity;
    private string _status = "";
    private int _screenWidth;
    private int _screenHeight;
    private bool _isCloseHovered;
    private bool _showCrew = true;
    private bool _showPrisoners;
    private bool _showPilots;
    private int _pilotIndex;
    private bool _historyMemorial;
    internal IReadOnlyList<string> CrewHistoryLines { get; private set; } = [];
    private PilotPromotionSnapshot? _visiblePromotion;
    private long _visiblePromotionRevision;
    private string? _submittedPilot;
    internal Task<DemoCampaignResponse>? PromotionRequest { get; private set; }
    internal string PromotionFeedback => _submittedPilot == SelectedPilotId && PromotionRequest is { } task
        ? PilotPromotionsPresentation.Feedback(task) : "";
    private int _prisonerScroll;
    internal IReadOnlyList<PrisonerSnapshot> Prisoners => _campaign?.Invoke()?.Company?.Prisoners?.Prisoners.ToArray() ?? [];

    /// <summary>Legacy open path: no carrier surface yet — renders the explicit unsupported state.</summary>
    public ShipScreen() : this(ShipViewModel.From(null)) { }

    public ShipScreen(ShipViewModel model) : this(model, 0, null) { }

    public ShipScreen(ShipViewModel model, int torpedoStock,
        Func<RearmDroneRequest, CancellationToken, ValueTask<CarrierCommandResponse>>? rearm, Func<string>? commandId = null,
        Func<DemoCampaignSnapshot?>? campaign = null,
        Func<DemoCampaignCommand, CancellationToken, ValueTask<DemoCampaignResponse>>? service = null,
        Func<CarrierOperationsSnapshot?>? carrier = null, Func<AuthoritativeSnapshot?>? world = null)
    {
        _model = model;
        _carrier = carrier;
        _world = world;
        _campaign = campaign;
        _service = service;
        _torpedoStock = Math.Max(0, torpedoStock);
        _rearm = rearm;
        _commandId = commandId ?? (() => Guid.NewGuid().ToString("N"));
        _drones = model.Drones.ToArray();
        _revision = model.Revision;
    }

    /// <summary>The request currently in flight; awaited by tests and never re-sent while non-null and pending.</summary>
    internal Task? PendingRearm;
    internal IReadOnlyList<ShipViewModel.DroneRow> Drones => _drones;
    internal IReadOnlyList<string> CrewLabels => _model.Crew.Select(c => ShipCrewPanel.EngineerLabel(c) ?? SensorCrewLabel(c)).ToArray();
    internal int TorpedoStock => _torpedoStock;
    internal int Revision => _revision;
    internal int SelectedRow => _selectedRow;
    internal int SelectedQuantity => _quantity;
    internal string Status => _status;
    internal bool IsPending => _controller.IsPending;
    /// <summary>Passenger capacity text from the latest authoritative demo snapshot; empty outside the demo campaign.</summary>
    internal IReadOnlyList<string> PassengerLines => _campaign is null ? []
        : PassengerCapacityPresentation.Lines(_campaign()?.Transport?.PassengerCapacity);

    public void OnActivated() => _isCloseHovered = false;

    public void OnDeactivated() { }

    public ScreenEvent OnKeyDown(Key key) =>
        key == Key.Escape ? ScreenEvent.CloseShip : ScreenEvent.None;

    private bool RescueMode => _world?.Invoke()?.CarrierOperations?.ShipClassId == "ship.rescue-shuttle" || _model.ShipClassId == "ship.rescue-shuttle";

    public ScreenEvent OnMouseDown(float x, float y, MouseButton button)
    {
        if (button != MouseButton.Left)
            return ScreenEvent.None;

        var hit = ShipLayout.HitTest(x, y, _screenWidth, _screenHeight);
        if (hit == ShipButton.Close)
            return ScreenEvent.CloseShip;

        // Click on the dimmed background outside the panel also closes it.
        if (!ShipLayout.IsInsidePanel(x, y, _screenWidth, _screenHeight))
            return ScreenEvent.CloseShip;

        if (_model.Unsupported || RescueMode)
            return ScreenEvent.None;

        float sx = x - ShipLayout.PanelLeft(_screenWidth), sy = y - ShipLayout.PanelTop(_screenHeight);
        if (sy >= 90 && sy <= 122 && sx >= 560 && sx <= 720 && _campaign?.Invoke()?.Progression is not null)
        {
            _showPilots = true;
            _showCrew = true;
            _showPrisoners = false;
            return ScreenEvent.None;
        }
        if (_showPilots && sy >= 160 && sy <= 192 && sx >= 1040 && sx <= 1340 && _campaign?.Invoke()?.Progression?.History is not null)
        {
            bool memorial = sx >= 1195;
            if (_historyMemorial != memorial)
            {
                _historyMemorial = memorial;
                _visiblePromotion = null;
                _pilotIndex = 0;
            }
            return ScreenEvent.None;
        }
        if (_showPilots && sy >= 160 && sy <= 192 && sx >= 730 && sx <= 1030)
        {
            _pilotIndex += sx < 880 ? -1 : 1;
            _visiblePromotion = null;
            return ScreenEvent.None;
        }
        if (_showPilots && sx >= 730 && sx <= 1340 && sy >= 535 && sy <= 607)
        {
            int choice = sy <= 567 ? 0 : sy >= 575 ? 1 : -1;
            if (choice >= 0) ChooseSpecialization(choice);
            return ScreenEvent.None;
        }
        if (sx >= 730 && sx <= 1340 && sy >= 90 && sy <= 122)
        {
            _showPilots = false;
            _showPrisoners = sx >= 880 && sx <= 1020;
            _showCrew = sx < 1030;
            return ScreenEvent.None;
        }
        if (!_showCrew && _service is not null && sx >= 730 && sx <= 1340)
        {
            if (sy >= 265 && sy <= 295) { _shipyard = sx >= 1030; return ScreenEvent.None; }
            if (_shipyard) { ClickShipyard(sx, sy); return ScreenEvent.None; }
            if (sy >= 300 && sy <= 332) { RequestRepair(_model.ShipId); return ScreenEvent.None; }
            if (sy >= 340 && sy <= 372 && _selectedRow >= 0) { RequestRepair(_drones[_selectedRow].Id); return ScreenEvent.None; }
            if (sy >= 530 && sy <= 562) { ConfirmRepair(); return ScreenEvent.None; }
            if (sy >= 650 && sy <= 682 && _selectedRow >= 0) { RequestDecoys(_drones[_selectedRow].Id); return ScreenEvent.None; }
            if (sy >= 690 && sy <= 722) { ConfirmDecoys(); return ScreenEvent.None; }
        }

        var (control, row) = ShipLayout.RearmHitTest(x, y, _screenWidth, _screenHeight, _drones.Length);
        switch (control)
        {
            case ShipButton.DroneRow:
                Select(row);
                break;
            case ShipButton.QuantityMinus:
                ChangeQuantity(-1);
                break;
            case ShipButton.QuantityPlus:
                ChangeQuantity(+1);
                break;
            case ShipButton.ConfirmRearm:
                StartRearm();
                break;
        }
        return ScreenEvent.None;
    }

    /// <summary>Convenience shortcut for a left click — kept for existing call sites/tests.</summary>
    public ScreenEvent OnMouseDown(float x, float y) => OnMouseDown(x, y, MouseButton.Left);

    public bool OnMouseMove(float x, float y)
    {
        var hit = ShipLayout.HitTest(x, y, _screenWidth, _screenHeight);
        _isCloseHovered = hit == ShipButton.Close;
        return _isCloseHovered;
    }

    public ScreenEvent OnMouseWheel(float x, float y, float delta)
    {
        if (RescueMode) return ScreenEvent.None;
        if (_showPrisoners && float.IsFinite(delta) && x >= ShipLayout.PanelLeft(_screenWidth) + 730 && y < ShipLayout.PanelTop(_screenHeight) + 430)
        {
            _prisonerScroll = Math.Clamp(_prisonerScroll - Math.Sign(delta), 0, Math.Max(0, Prisoners.Count - 6));
            return ScreenEvent.None;
        }
        if (float.IsFinite(delta) && delta != 0 && y >= ShipLayout.PanelTop(_screenHeight) + 500)
            _memorialScroll = Math.Clamp(_memorialScroll - Math.Sign(delta), 0, Math.Max(0, Memorial.Length - VisibleMemorialRows));
        return ScreenEvent.None;
    }

    private void Select(int index)
    {
        if (index < 0 || index >= _drones.Length)
            return;
        if (_drones[index].Destroyed)
        {
            // A destroyed drone can never receive torpedoes; the row stays visible but unselectable.
            _status = CampaignRoundtripPresentation.RearmReason("destroyed_drone");
            return;
        }
        _selectedRow = index;
        _quantity = MaxQuantity(index);
        _status = Explanation(index);
    }

    private int MaxQuantity(int index)
    {
        var drone = _drones[index];
        return ShipWingPanel.MaxSelectableQuantity(drone.AmmoCapacity - drone.AmmoCurrent, _torpedoStock);
    }

    private string Explanation(int index)
    {
        var drone = _drones[index];
        int max = MaxQuantity(index);
        if (drone.AmmoCurrent >= drone.AmmoCapacity) return "magazine full";
        if (_torpedoStock <= 0) return "no torpedoes in the hold";
        if (max <= 0) return "nothing to transfer";
        return ShipWingPanel.PreviewText(drone.AmmoCurrent, drone.AmmoCapacity, _torpedoStock, max);
    }

    private void ChangeQuantity(int delta)
    {
        if (_selectedRow < 0)
            return;
        int max = MaxQuantity(_selectedRow);
        _quantity = ShipWingPanel.ClampQuantity(_quantity + delta, max);
        var drone = _drones[_selectedRow];
        _status = max <= 0
            ? Explanation(_selectedRow)
            : ShipWingPanel.PreviewText(drone.AmmoCurrent, drone.AmmoCapacity, _torpedoStock, _quantity);
    }

    private void StartRearm()
    {
        if (PendingService is { IsCompleted: false }) return;
        if (_rearm is null)
        {
            _status = "rearm is not available for this ship";
            return;
        }
        if (_selectedRow < 0)
        {
            _status = "select a drone to rearm";
            return;
        }
        var drone = _drones[_selectedRow];
        if (drone.Destroyed)
            return;
        int max = MaxQuantity(_selectedRow);
        int quantity = ShipWingPanel.ClampQuantity(_quantity, max);
        if (quantity <= 0)
        {
            _status = Explanation(_selectedRow);
            return;
        }
        // The pending barrier guarantees a double-click sends exactly one request.
        if (!_controller.TryBegin(quantity))
            return;
        _status = Localization.Get("Demo.Rearm.Pending");
        PendingRearm = SubmitAsync(drone.Id, quantity, _revision, _controller);
    }

    private async Task SubmitAsync(string droneId, int quantity, int revision, ShipRearmController controller)
    {
        try
        {
            var request = new RearmDroneRequest(_commandId(), _model.ShipId, droneId, quantity, revision);
            var response = await _rearm!(request, CancellationToken.None).ConfigureAwait(true);
            if (response.Snapshot is { } snapshot) Rebuild(snapshot);
            // Every authoritative response — accepted or rejected — carries the current revision, so a
            // stale-revision retry uses it even when the engine sends no Snapshot with the rejection.
            _revision = response.Revision;
            if (response.Accepted)
            {
                if (response.Snapshot is null) ApplyTransfer(droneId, response.Transferred);
                else _torpedoStock = Math.Max(0, _torpedoStock - response.Transferred);
                _status = string.Format(Localization.Get("Demo.Rearm.Confirmed"), response.Transferred);
                if (_selectedRow >= 0) _quantity = MaxQuantity(_selectedRow);
            }
            else
            {
                // A rejection transfers nothing: the magazine stays exactly as it was.
                _status = CampaignRoundtripPresentation.RearmReason(response.Reason);
                if (_selectedRow >= 0) _quantity = ShipWingPanel.ClampQuantity(_quantity, MaxQuantity(_selectedRow));
            }
        }
        catch (Exception)
        {
            // Transport failure: keep the last authoritative magazine and replace the in-flight status
            // with an explicit error so the player can retry; the pending barrier is released below.
            _status = CampaignRoundtripPresentation.RearmReason("unavailable");
        }
        finally
        {
            controller.End();
        }
    }

    private void ApplyTransfer(string droneId, int transferred)
    {
        if (transferred <= 0)
            return;
        int index = Array.FindIndex(_drones, drone => drone.Id == droneId);
        if (index < 0)
            return;
        var drone = _drones[index];
        _drones[index] = drone with { AmmoCurrent = Math.Min(drone.AmmoCapacity, drone.AmmoCurrent + transferred) };
        _torpedoStock = Math.Max(0, _torpedoStock - transferred);
    }

    private void Rebuild(CarrierOperationsSnapshot snapshot)
    {
        string? selectedId = _selectedRow >= 0 && _selectedRow < _drones.Length ? _drones[_selectedRow].Id : null;
        _revision = snapshot.Revision;
        _model = ShipViewModel.From(snapshot, _campaign?.Invoke()?.SensorOperator);
        _drones = _model.Drones.ToArray();
        int index = selectedId is null ? -1 : Array.FindIndex(_drones, drone => drone.Id == selectedId);
        _selectedRow = index;
        if (index >= 0) _quantity = ShipWingPanel.ClampQuantity(_quantity, MaxQuantity(index));
    }

    private readonly Func<AuthoritativeSnapshot?>? _world;
    internal static IEnumerable<string> RescueRows(AuthoritativeSnapshot? world)
    {
        if (world?.CarrierOperations is not { ShipClassId: "ship.rescue-shuttle" } ship || ship.ShipId != world.PlayerShipObjectId) yield break;
        static string Line(string key, params object[] args) => string.Format(Localization.Get("Ship.Rescue." + key), args);
        yield return Line("Title", ship.HullCurrent, ship.HullMax);
        string captain = ship.Crew.IsDefaultOrEmpty ? "—" : ship.Crew.FirstOrDefault(c => c.Role == CrewRole.Captain)?.DisplayName ?? "—";
        yield return Line("Seat", captain, ship.CabinReservation?.FreeCabins ?? 0);
        if (world.RescueShuttle is { } supplies && supplies.ShipId == ship.ShipId)
        {
            yield return Line("Reserve", supplies.EmergencyRations);
            if (world.DemoCampaign?.Transport?.PassengerCapacity?.LifeSupportReason == PassengerCapacityReasons.InsufficientFoodRations)
                yield return Line("FoodShortage");
        }
        if (world.InstalledModules.IsDefaultOrEmpty) yield break;
        int i = 0;
        foreach (var module in world.InstalledModules.OrderBy(m => m.ModuleId, StringComparer.Ordinal))
            if (module.CargoCapacityKg is long max && module.AvailableCapacityKg is long free)
                yield return Line("Hold", ++i, max - free, max, free);
        if (world.InstalledModules.FirstOrDefault(m => m.FuelCapacityKg != null) is { } engine)
        {
            if (world.RescueShuttle is { } fuel && fuel.ShipId == ship.ShipId)
            {
                static string Amount(decimal n) => n is > 0 and < 0.01m ? "<" + 0.01m.ToString("0.00") : n.ToString("0.##");
                yield return Line("Tank", Amount(fuel.FuelKg), engine.FuelCapacityKg ?? 0);
                yield return Line("Range", Amount(fuel.RangeKm));
                if (!fuel.HasThrust) yield return Line("NoThrust");
            }
            else yield return Line("Tank", engine.FuelAmountKg ?? 0, engine.FuelCapacityKg ?? 0);
        }
    }

    public void Render(SKCanvas canvas, int width, int height)
    {
        // A loaded snapshot may reuse a revision; assignment changes must not retain the old operator.
        if (_carrier?.Invoke() is { } live) Rebuild(live);
        _screenWidth = width;
        _screenHeight = height;

        float pl = ShipLayout.PanelLeft(width);
        float pt = ShipLayout.PanelTop(height);
        var panelRect = new SKRect(pl, pt, pl + ShipLayout.PanelWidth, pt + ShipLayout.PanelHeight);
        TabletopStyle.Panel(canvas, panelRect);

        float cx = pl + ShipLayout.PanelWidth / 2f;
        var rows = RescueRows(_world?.Invoke()).ToArray();
        if (rows.Length > 0)
        {
            _selectedRow = -1;
            SelectedPilotId = null;
            _showPilots = _showPrisoners = false;
            _showCrew = true;
            _repairState = null;
            float y = pt + 84;
            foreach (var row in rows)
            {
                foreach (var part in WrapToWidth(row, ShipLayout.PanelWidth - 96, MenuStyle.TextStatus))
                    canvas.DrawText(part, cx, y += 36, MenuStyle.TextStatus);
            }
            DrawCloseButton(canvas, pl, pt);
            return;
        }
        if (_world?.Invoke()?.DemoCampaign?.Shop is { LightCarrier: true } ship)
        {
            string modules = string.Join("   ·   ", ship.Slots.Where(s => s.Kind == AuroraSlotKind.Equipment)
                .Select(s => Localization.Get("Aurora.Store." + (s.ItemId ?? "free")) + (s.Operational ? "" : " !")));
            canvas.DrawText(ControlText.Ellipsize(modules, ShipLayout.PanelWidth - 110, MenuStyle.TextStatus),
                cx, pt + ShipLayout.TitleY, MenuStyle.TextStatus);
        }
        else canvas.DrawText("SHIP", cx, pt + ShipLayout.TitleY, MenuStyle.TextTitle);

        float textY = pt + ShipLayout.BodyStartY;
        if (_model.Unsupported)
        {
            canvas.DrawText("Ship overview: not available for this ship", cx, textY, MenuStyle.TextStatus);
            textY += ShipLayout.BodyLineHeight;
        }
        else
        {
            using var bodyPaint = new SKPaint { Color = MenuStyle.TextStatus.Color, TextSize = 16, IsAntialias = true, TextAlign = SKTextAlign.Left };
            canvas.DrawText($"{_model.Name} ({_model.ShipClassId}) — hull {_model.HullCurrent}/{_model.HullMax}",
                cx, pt + 80, MenuStyle.TextStatus);

            // Wing panel (left half): one row per owned drone, destroyed/disabled never shown ready.
            var (wl, wt, _, _) = ShipLayout.WingPanelLocalRect();
            canvas.DrawText($"wing · torpedoes in hold {_torpedoStock}", pl + wl + ShipLayout.WingRowInset,
                pt + wt + 20, bodyPaint);
            for (int i = 0; i < _drones.Length; i++)
            {
                var drone = _drones[i];
                var row = ShipLayout.WingRowLocalRect(i);
                var rect = new SKRect(pl + row.Left, pt + row.Top, pl + row.Right, pt + row.Bottom);
                if (i == _selectedRow)
                {
                    using var highlight = new SKPaint { Color = MenuStyle.ColorButtonHover, Style = SKPaintStyle.Fill };
                    canvas.DrawRect(rect, highlight);
                }
                string marker = i == _selectedRow ? "› " : "  ";
                string state = ShipWingPanel.DroneStateLabel(drone.Destroyed, drone.Disabled, drone.Uncrewed);
                canvas.DrawText($"{marker}{drone.Id} — ammo {ShipWingPanel.DroneAmmoText(drone.AmmoCurrent, drone.AmmoCapacity)} ({state})",
                    rect.Left + 6, rect.Top + 19, bodyPaint);
            }
            if (_selectedRow >= 0)
                DrawRearmControls(canvas, pl, pt);

            if (_campaign?.Invoke()?.Progression is not null)
                DrawLocalButton(canvas, pl, pt, (560, 90, 720, 122), PilotExperiencePresentation.Text("Title"), true);
            DrawLocalButton(canvas, pl, pt, (730, 90, 870, 122), Localization.Get("Ship.Crew"), true);
            DrawLocalButton(canvas, pl, pt, (880, 90, 1020, 122), Localization.Get("Prisoners.Title"), true);
            DrawLocalButton(canvas, pl, pt, (1030, 90, 1340, 122), Localization.Get("Demo.Replacement.Services"), true);
            // Crew, sensor and passenger information share one tab, separate from service controls.
            if (_showPilots) DrawPilots(canvas, pl, pt, bodyPaint);
            else if (_showPrisoners)
            {
                var prisoners = Prisoners;
                var capacity = _campaign?.Invoke()?.Transport?.PassengerCapacity;
                canvas.DrawText(string.Format(Localization.Get("Prisoners.CabinCount"), prisoners.Count, capacity?.FreeCabins ?? 0), pl + 730, pt + 155, bodyPaint);
                float y = pt + 185;
                foreach (string line in WrapToWidth(Localization.Get("Prisoners.Upkeep"), 600, bodyPaint))
                { canvas.DrawText(line, pl + 730, y, bodyPaint); y += 22; }
                if (prisoners.Count == 0) canvas.DrawText(Localization.Get("Prisoners.Empty"), pl + 730, y + 25, bodyPaint);
                _prisonerScroll = Math.Clamp(_prisonerScroll, 0, Math.Max(0, prisoners.Count - 6));
                foreach (var prisoner in prisoners.Skip(_prisonerScroll).Take(6))
                { canvas.DrawText(prisoner.DisplayName + " · " + Localization.Get("Prisoners.Captured"), pl + 730, y += 26, bodyPaint); }
            }
            else if (_showCrew)
            {
                var (cl, ct, cr, _) = ShipLayout.CrewPanelLocalRect();
                float crewY = pt + ct + 60;
                foreach (var member in _model.Crew)
                {
                    canvas.DrawText(ShipCrewPanel.EngineerLabel(member) ?? SensorCrewLabel(member), pl + cl, crewY, bodyPaint);
                    crewY += ShipLayout.BodyLineHeight;
                }
                DrawSensorOperator(canvas, pl + cl, crewY, bodyPaint);
                crewY += 2 * ShipLayout.BodyLineHeight;

                // Passenger cabins (EP-0034 US-0001): shown under the crew list, read-only engine numbers.
                crewY += ShipLayout.BodyLineHeight / 2f;
                foreach (var line in PassengerLines)
                    foreach (var row in WrapToWidth(line, cr - cl, MenuStyle.TextStatus))
                    {
                        canvas.DrawText(row, pl + cl, crewY, MenuStyle.TextStatus);
                        crewY += ShipLayout.BodyLineHeight;
                    }
            }
        }

        if (_campaign is not null)
        {
            var company = _campaign()?.Company;
            var summary = company?.Roundtrip;
            using var text = new SKPaint { Color = MenuStyle.TextStatus.Color, TextSize = 18, IsAntialias = true };
            canvas.DrawText(CampaignRoundtripPresentation.Summary(summary), pl + 32, pt + 440, text);
            canvas.DrawText(company?.Outcome?.RecoveryReason is not null
                ? CampaignOutcomePresentation.Guidance(company.Outcome)
                : CampaignRoundtripPresentation.Guidance(summary), pl + 32, pt + 468, text);
            DrawMemorial(canvas, pl, pt);
        }
        DrawCloseButton(canvas, pl, pt);
        if (!_showCrew) DrawServices(canvas, pl, pt);
    }

    internal string? SelectedPilotId { get; private set; }
    internal IReadOnlyList<string> PilotLines { get; private set; } = [];

    private void DrawPilots(SKCanvas canvas, float left, float top, SKPaint paint)
    {
        var campaign = _campaign?.Invoke();
        var progression = campaign?.Progression;
        var history = progression?.History;
        var entries = _historyMemorial ? history?.MemorialEntries.ToArray() :
            history?.LiveEntries.OrderByDescending(e => e.Member.Role == CrewRole.Pilot).ToArray();
        var legacy = entries is null && !_historyMemorial ? _model.Crew.Where(c => c.Role == CrewRole.Pilot).ToArray() : [];
        int count = entries?.Length ?? legacy.Length;
        _pilotIndex = Math.Clamp(_pilotIndex, 0, Math.Max(0, count - 1));
        var entry = entries?.ElementAtOrDefault(_pilotIndex);
        var person = entry?.Member;
        var previous = legacy.ElementAtOrDefault(_pilotIndex);
        SelectedPilotId = person?.Id ?? previous?.Id;
        string? name = person?.DisplayName ?? previous?.DisplayName;
        if (history is not null)
        {
            DrawLocalButton(canvas, left, top, (1040, 160, 1190, 192), CrewHistoryPresentation.Text("Live"), _historyMemorial);
            DrawLocalButton(canvas, left, top, (1195, 160, 1340, 192), CrewHistoryPresentation.Text("Memorial"), !_historyMemorial);
        }
        DrawLocalButton(canvas, left, top, (730, 160, 870, 192), PilotExperiencePresentation.Text("Previous"), _pilotIndex > 0);
        DrawLocalButton(canvas, left, top, (880, 160, 1030, 192), PilotExperiencePresentation.Text("Following"), _pilotIndex < count - 1);
        var experience = progression?.Experience.FirstOrDefault(e => e.CrewId == SelectedPilotId);
        PilotLines = name is null ? [CrewHistoryPresentation.Text(_historyMemorial ? "EmptyMemorial" : "EmptyLive")] :
            experience is not null && progression is not null && !_historyMemorial
                ? PilotExperiencePresentation.Lines(name, experience, progression) : [name];
        CrewHistoryLines = entry is null ? [] : CrewHistoryPresentation.Lines(entry);
        if (person is not null)
        {
            var portraits = PilotPortraitCatalog.Default;
            if (portraits.TryGet(person.Id, person.PortraitAssetId, out var portrait))
                canvas.DrawBitmap(portrait, PilotPortraitCatalog.SourceRect(portrait),
                    new SKRect(left + 1268, top + 209, left + 1338, top + 279));
        }
        _visiblePromotionRevision = campaign?.Revision ?? 0;
        _visiblePromotion = progression?.Promotions.FirstOrDefault(p => p.CrewId == SelectedPilotId);
        if (_visiblePromotion is { } promotion)
        {
            PilotLines = PilotLines.Concat(PilotPromotionsPresentation.Lines(promotion)).ToArray();
            for (int i = 0; i < Math.Min(2, promotion.Choices.Length); i++)
            {
                int buttonTop = 535 + 40 * i;
                var option = promotion.Choices[i];
                DrawLocalButton(canvas, left, top, (730, buttonTop, 1340, buttonTop + 32),
                    PilotPromotionsPresentation.Preview(option), CanChoose());
            }
        }
        if (PromotionFeedback.Length > 0)
            canvas.DrawText(PromotionFeedback, left + 730, top + 638, paint);
        float y = top + 225;
        foreach (string line in PilotLines)
            foreach (string wrapped in WrapToWidth(line, y < top + 295 ? 520 : 610, paint))
            {
                canvas.DrawText(wrapped, left + 730, y, paint);
                y += 25;
            }
        float detailY = _historyMemorial || experience is null ? y + 10 : top + 670;
        foreach (var line in CrewHistoryLines)
            foreach (var wrapped in WrapToWidth(line, 605, paint))
            {
                canvas.DrawText(wrapped, left + 730, detailY, paint);
                detailY += 23;
            }
    }

    private bool CanChoose() => _service is not null && PromotionRequest is not { IsCompleted: false } &&
        !(PromotionRequest is { IsCompletedSuccessfully: true } task && task.Result.Applied &&
          _submittedPilot == SelectedPilotId && _visiblePromotionRevision < task.Result.Revision);

    private void ChooseSpecialization(int index)
    {
        if (!CanChoose() || _visiblePromotion is not { } pilot || index >= pilot.Choices.Length) return;
        _submittedPilot = pilot.CrewId;
        var command = new ChooseSpecializationCommand(_commandId(), _visiblePromotionRevision, pilot.CrewId, pilot.Choices[index].Id);
        PromotionRequest = SendPromotion(command);
    }

    private async Task<DemoCampaignResponse> SendPromotion(ChooseSpecializationCommand command)
    {
        try { return await _service!(command, CancellationToken.None); }
        catch (Exception) { return new(command.CommandId, false, DemoCampaignReasons.Unavailable, command.ExpectedRevision); }
    }

    internal void RequestRepair(string target)
    {
        if (_service is null || PendingService is { IsCompleted: false } || IsPending) return;
        _decoyQuote = null;
        PendingService = SubmitService(new RepairQuoteRequest(_commandId(),
            Math.Max(_serviceRevision ?? 0, _campaign?.Invoke()?.Revision ?? 0), target));
    }

    internal void ConfirmRepair()
    {
        if (_service is null || PendingService is { IsCompleted: false } || IsPending || _repairState?.Quote is not { } quote) return;
        PendingService = SubmitService(new RepairCommand(_commandId(), quote.Revision, quote.Id, quote.TargetId));
    }

    private async Task SubmitService(DemoCampaignCommand command)
    {
        ServiceStatus = Localization.Get("Demo.Repair.Pending");
        try
        {
            var response = await _service!(command, CancellationToken.None);
            _serviceRevision = response.Revision;
            if (response.Applied)
            {
                _repairState = response.StationRepair;
                ServiceStatus = StationRepairPresentation.Summary(_repairState);
            }
            else { _repairState = null; ServiceStatus = StationRepairPresentation.Reason(response.Reason); }
        }
        catch (Exception) { _repairState = null; ServiceStatus = StationRepairPresentation.Reason("unavailable"); }
    }

    private void DrawServices(SKCanvas canvas, float pl, float pt)
    {
        if (_service is null) return;
        DrawLocalButton(canvas, pl, pt, (730, 265, 1020, 295), Localization.Get("Demo.Replacement.Services"), true);
        DrawLocalButton(canvas, pl, pt, (1030, 265, 1340, 295), Localization.Get("Demo.Replacement.Tab"), true);
        if (_shipyard) { DrawShipyard(canvas, pl, pt); return; }
        DrawSupply(canvas, pl, pt);
        bool ready = PendingService is not { IsCompleted: false };
        DrawLocalButton(canvas, pl, pt, (730, 300, 1340, 332), Localization.Get("Demo.Repair.QuoteCarrier"), ready);
        DrawLocalButton(canvas, pl, pt, (730, 340, 1340, 372), Localization.Get("Demo.Repair.QuoteDrone"), ready && _selectedRow >= 0);
        using var paint = new SKPaint { Color = MenuStyle.TextStatus.Color, TextSize = 16, IsAntialias = true };
        canvas.Save();
        canvas.ClipRect(new SKRect(pl + 730, pt + 380, pl + 1370, pt + 525));
        canvas.DrawText(ServiceStatus.Length == 0 ? StationRepairPresentation.Summary(null) : ServiceStatus, pl + 730, pt + 400, paint);
        float y = pt + 425;
        if (_repairState?.Quote is { } quote)
            foreach (var line in quote.Items)
            {
                canvas.DrawText(string.Format(Localization.Get("Demo.Repair.Line"), Localization.Get("Demo.Repair." + line.Kind),
                    line.Quantity, line.UnitPrice, line.Total), pl + 730, y, paint);
                y += 24;
            }
        if (_repairState?.LastResult is { } result && _repairState.Quote is null)
            canvas.DrawText($"{Localization.Get("Demo.Repair.hull")}: {result.Before.Hull} → {result.After.Hull}; " +
                $"{Localization.Get("Demo.Repair.armor")}: {result.Before.Armor} → {result.After.Armor}", pl + 730, y, paint);
        canvas.Restore();
        DrawLocalButton(canvas, pl, pt, (730, 530, 1340, 562), Localization.Get("Demo.Repair.Confirm"), ready && _repairState?.Quote is not null);
    }

    /// <summary>Greedy word wrap so localized explanations stay inside the crew panel.</summary>
    internal static IReadOnlyList<string> WrapToWidth(string text, float width, SKPaint paint)
    {
        var rows = new List<string>();
        string current = "";
        foreach (var word in text.Split(' ', StringSplitOptions.RemoveEmptyEntries))
        {
            string candidate = current.Length == 0 ? word : current + " " + word;
            if (current.Length > 0 && paint.MeasureText(candidate) > width)
            {
                rows.Add(current);
                current = word;
            }
            else
            {
                current = candidate;
            }
        }
        if (current.Length > 0) rows.Add(current);
        return rows;
    }

    private void DrawRearmControls(SKCanvas canvas, float panelLeft, float panelTop)
    {
        using var bodyPaint = new SKPaint { Color = MenuStyle.TextStatus.Color, TextSize = 15, IsAntialias = true, TextAlign = SKTextAlign.Left };
        var drone = _drones[_selectedRow];
        int max = MaxQuantity(_selectedRow);
        int quantity = ShipWingPanel.ClampQuantity(_quantity, max);
        bool confirmEnabled = _rearm is not null && quantity > 0 && !_controller.IsPending;

        DrawLocalButton(canvas, panelLeft, panelTop, ShipLayout.RearmMinusLocalRect(_drones.Length), "−",
            quantity > 0 && !_controller.IsPending);
        DrawLocalButton(canvas, panelLeft, panelTop, ShipLayout.RearmPlusLocalRect(_drones.Length), "+",
            quantity < max && !_controller.IsPending);
        DrawLocalButton(canvas, panelLeft, panelTop, ShipLayout.RearmConfirmLocalRect(_drones.Length), Localization.Get("Demo.Rearm.Action"),
            confirmEnabled);

        var controls = ShipLayout.RearmControlsLocalRect(_drones.Length);
        float x = panelLeft + controls.Left;
        var preview = max > 0
            ? ShipWingPanel.PreviewText(drone.AmmoCurrent, drone.AmmoCapacity, _torpedoStock, quantity)
            : Explanation(_selectedRow);
        canvas.DrawText($"quantity {quantity} · {preview}", x, panelTop + controls.Top + 52, bodyPaint);
        if (_status.Length > 0)
            canvas.DrawText(_status, x, panelTop + controls.Top + 72, bodyPaint);
    }

    private static void DrawLocalButton(SKCanvas canvas, float panelLeft, float panelTop,
        (float Left, float Top, float Right, float Bottom) local, string text, bool enabled)
    {
        var rect = new SKRect(panelLeft + local.Left, panelTop + local.Top, panelLeft + local.Right, panelTop + local.Bottom);
        MenuStyle.DrawButton(canvas, rect, text, enabled ? ButtonState.Normal : ButtonState.Disabled);
    }

    private void DrawCloseButton(SKCanvas canvas, float panelLeft, float panelTop)
    {
        var (left, top, right, bottom) = ShipLayout.CloseButtonLocalRect();
        var rect = new SKRect(panelLeft + left, panelTop + top, panelLeft + right, panelTop + bottom);

        MenuStyle.DrawButton(canvas, rect, "×", _isCloseHovered ? ButtonState.Hovered : ButtonState.Normal);
    }
}
