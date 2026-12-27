using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Client.UI.Controls;
using DeepSpaceSaga.Client.UI.Screens.TacticalBattle;
using System.Collections.Immutable;
using System.Globalization;
using SkiaSharp;

namespace DeepSpaceSaga.Client.UI.Screens.GameSession;

internal enum MapFitMode { Target, Route, System }
[Flags]
internal enum MapLayerFlags { Orbits = 1, Territories = 2, Fields = 4, PointsOfInterest = 8, All = 15 }

public sealed partial class GameSessionScreen
{
    private readonly TacticalBattleInputSettings _tacticalBattleInputs;
    private readonly ShortcutButton _tacticalBattleEntry = new("");
    private bool BaseReady => _buffer.Latest?.Snapshot.DemoCampaign?.Transport?.StationJobs?.Obligations
        .Any(Station.AuroraShopScreen.CanLaunch) == true;
    private bool FlyingShuttle => BoundToRescue && _buffer.Latest?.Snapshot.DemoCampaign?.Shop?.LightCarrier != true || _buffer.Latest?.Snapshot is { PlayerShipObjectId: { } id } snapshot && IsRescueMarker(snapshot.CarrierOperations, id);
    internal static bool BattleAvailable(bool shuttle, bool baseReady, bool shop, DemoOpeningPhase? opening) =>
        !shuttle && (baseReady || opening == DemoOpeningPhase.ReadyForAmbush || (!PublicDemoProfile.Enabled && !shop));

    private bool CanOpenTacticalBattle => _handle is { Failure: null } &&
        BattleAvailable(FlyingShuttle, BaseReady, _handle.DemoCampaign?.Shop != null, _handle.DemoCampaign?.Opening?.Phase);
    internal SKRect TacticalBattleEntryBounds => CanOpenTacticalBattle ? _tacticalBattleEntry.Bounds : SKRect.Empty;
    internal string TacticalBattleHint => BaseReady ? Localization.Get("Aurora.Job.launch") : FlyingShuttle ? string.Empty : !PublicDemoProfile.Enabled && _tacticalBattleInputs.ShortcutAvailable
        ? string.Format(CultureInfo.InvariantCulture, BattleFormat.Localize("OpenHint"), _tacticalBattleInputs.TacticalBattle)
        : BattleFormat.Localize("BattleTitle");
    private readonly TacticalMapSettings _configuredMapSettings;
    private TacticalMapSettings _mapSettings;
    private double _chapterRadius;

    private void UpdateChapterScale()
    {
        double radius = ChapterSurvey == null ? 0 : _mapPresentationSnapshot?.SolarSystemMap?.SystemRadius ?? 0;
        if (_chapterRadius == radius) return;
        _chapterRadius = radius;
        _mapSettings = radius > 0 ? _configuredMapSettings.ForAurora(radius) : _configuredMapSettings;
        ScaleTargets = _mapSettings.ScaleTargets;
    }

    private void ShowChapterOverview(AuroraSurvey survey, double ppu)
    {
        _zoomTransition.Cancel();
        _isFocusAttachedToPlayer = false;
        _isPanningMap = false;
        var free = AvailableMapRect();
        _camera.SetZoom(ppu, _mapSettings.MinimumPpu, LocalMaximumPpu);
        // On smaller displays keep the arrival markers clear of the HUD at the same physical scale.
        double right = Math.Max(survey.LocalBeacon.X, survey.StationSignal.X) * ppu;
        double bottom = Math.Max(survey.LocalBeacon.Y, survey.StationSignal.Y) * ppu;
        double sunX = Math.Min(free.MidX, free.Right - right - 48);
        double sunY = Math.Min(free.MidY - bottom / 2 - 64, free.Bottom - bottom - 64);
        _camera.SetFocus((_viewportW / 2d - sunX) / ppu, (_viewportH / 2d - sunY) / ppu);
        UpdateMapClusters();
        RecomputeActiveObjectId();
    }

    private readonly CameraZoomTransition _zoomTransition = new();
    private bool _mapCameraInitialized;
    private AuthoritativeSnapshot? _mapPresentationSnapshot;
    private MapWorldIdentity? _mapWorldIdentity;
    private long _mapWorldSnapshotTime;
    private ulong _mapWorldSnapshotSequence, _mapRevision;
    internal MapDetailLevel MapDetail { get; private set; } = MapDetailLevel.Local;
    private double MapReferenceSpeed => MapScalePolicy.ReferenceSpeed(_mapSettings,
        _mapPresentationSnapshot?.ClusterMap?.Geography?.ReferenceSpeedKmS ?? _mapSettings.ReferenceSpeedKmS);
    internal double LocalMaximumPpu => MapScalePolicy.MaximumPpu(_mapSettings, _viewportW, _viewportH, MapReferenceSpeed);
    internal string RulerReferenceText(double meters) => string.Format(CultureInfo.InvariantCulture,
        Localization.Get("Map.ReferenceTime"), meters / 1000 / MapReferenceSpeed * 300 / 3600, MapReferenceSpeed);

    internal bool UpdateMapWorld(AuthoritativeSnapshot? snapshot)
    {
        if (snapshot is null) return false;
        var identity = MapDetailPolicy.IdentifyWorld(snapshot);
        bool changed = _mapWorldIdentity is { } previous && (previous != identity ||
            snapshot.WorldRevision != _mapRevision || snapshot.SnapshotSequence < _mapWorldSnapshotSequence ||
            snapshot.SnapshotSequence != _mapWorldSnapshotSequence && snapshot.MotionTimeMs < _mapWorldSnapshotTime);
        _mapRevision = snapshot.WorldRevision;
        _mapWorldIdentity = identity;
        _mapWorldSnapshotTime = snapshot.MotionTimeMs;
        _mapWorldSnapshotSequence = snapshot.SnapshotSequence;
        if (!changed) return false;
        CancelManeuverInput(sendReleases: false);
        LastManeuverCommandId = ManeuverFeedback = null;
        _maneuverSendTask = null;
        _pointObject = _passNotice = _routeIssue = _routeObject = null;
        _pausedDraft = null; _routeGoal = null; _routeRow = 0; _routeCoordinate = default;
        _proposal = null; _mapPoint = null; _pickRoute = false; _flightCard = new();
        _flightCard.Observe(snapshot);
        _flightSend = null; _fallback = null; _routeLine = null; _routeSnapshot = null; _estimatedWorld = null; _estimate = null;
        _draftForecast.Clear(); _liveForecast.Clear();
        _maneuverForecast.Clear();
        _speedInput = _numberInput = null; _dragRoute = -1; _routeActions.Clear();
        _warningSnapshot = null; _earlyMs = null; _orbitSnapshot = _portSnapshot = _escapeSnapshot = null;
        _zoomTransition.Cancel(); _mapCameraInitialized = false; MapDetail = MapDetailLevel.Local;
        _mapClusters.Clear(); _mapSummaryLabels.Clear(); _visibleSummaryLabels.Clear(); _mapSummaryLabelRects.Clear();
        _clusteredObjectIds.Clear(); _clusterCells.Clear(); _clusterCellPool.Clear(); _districtOrbitMemberIds.Clear();
        _selectionCycle = []; _selectionCycleIndex = 0;
        _fittedBeltId = null; _fittedClusterId = null;
        _selectedFieldId = null; _selectedPoiId = null; _selectedObjectId = snapshot.SelectedObjectId; _activeObjectId = null;
        _isPanningMap = false; _hasMousePosition = false; _isFocusAttachedToPlayer = true;
        _pausedVisualAnchors.Clear(); _visualCorrections.Clear(); _lastSnapshotBaselineObjects.Clear(); _hasSnapshotBaseline = false;
        _initialTrailBootstrapObjectIds.Clear(); _trailStore = new ObjectTrailStore(_predictor, _timestampProvider);
        return true;
    }
    private SKRect _mapToolbarRect;
    private readonly SKRect[] _mapViewButtons = new SKRect[12];
    private readonly SKPaint _mapMarkerPaint = new() { IsAntialias = true };
    private readonly HashSet<string> _clusteredObjectIds = new(StringComparer.Ordinal);
    private readonly List<MapCluster> _mapClusters = new();
    private readonly HashSet<string> _districtOrbitMemberIds = new(StringComparer.Ordinal);
    private readonly List<SummaryLabel> _mapSummaryLabels = new();
    private readonly List<SummaryLabel> _visibleSummaryLabels = new();
    private readonly List<SKRect> _mapSummaryLabelRects = new();
    private readonly record struct SummaryLabel(int ClusterIndex, string Text, SKRect Bounds);
    internal IReadOnlyList<SKRect> MapSummaryLabels => _visibleSummaryLabels.Select(l => l.Bounds).ToArray();
    private readonly Dictionary<(double X, double Y), List<ObjectRenderState>> _clusterCells = new();
    private readonly Stack<List<ObjectRenderState>> _clusterCellPool = new();
    private readonly List<SKRect> _mapObstacles = new();
    private int _freeViewportHash;
    private SKRect _freeViewport;
    private ImmutableArray<ClusterStationData> _indexedStations;
    private readonly HashSet<string> _stationIds = new(StringComparer.Ordinal);
    private string? _fittedBeltId;
    private string? _fittedClusterId;
    internal MapLayerFlags MapLayers { get; private set; } = MapLayerFlags.All & ~MapLayerFlags.PointsOfInterest;
    internal bool ShowOrbits => MapLayers.HasFlag(MapLayerFlags.Orbits);
    private void ToggleMapLayer(MapLayerFlags layer)
    {
        MapLayers ^= layer;
        if (!MapLayers.HasFlag(MapLayerFlags.Fields)) _selectedFieldId = null;
        if (!MapLayers.HasFlag(MapLayerFlags.PointsOfInterest)) _selectedPoiId = null;
        _selectionCycle = []; _selectionCycleIndex = 0;
    }
    internal IReadOnlyDictionary<string, ObjectLabelGeometry> MapLabels => _labelRenderer.Geometries;
    internal IReadOnlyList<SKRect> MapViewButtonRects => _mapViewButtons;
    internal SKRect MapToolbarRect => _mapToolbarRect;
    internal int MapClusterCount => _mapClusters.Count;
    internal IReadOnlySet<string> AggregatedMapObjectIds => _clusteredObjectIds;
    internal bool IsZoomAnimating => _zoomTransition.Active;
    private readonly record struct MapCluster(double X, double Y, int Count, MapWorldBounds Bounds, string? Name = null,
        string? ClusterId = null, MapOrbitCurve? Orbit = null);
    private string[] _selectionCycle = [];
    private int _selectionCycleIndex;
    private float _selectionCycleX, _selectionCycleY;

    private (string? Id, int Kind) PickMapItem(float x, float y)
    {
        var candidates = new List<(string Id, int Kind, int Priority, double Distance)>();
        var labelCandidates = new List<(string Id, int Kind, int Priority, double Distance)>();
        foreach (var state in _renderStates)
        {
            if (_clusteredObjectIds.Contains(state.Pose.ObjectId)) continue;
            var p = _camera.WorldToScreen(state.Pose.X, state.Pose.Y, _viewportW, _viewportH);
            double distance = double.Hypot(p.X - x, p.Y - y);
            if (distance <= ObjectHitTestRadiusPx)
                candidates.Add((state.Pose.ObjectId, 0, GetClickPriority(state), distance));
            else if (HasSelectableMapLabel(state.Source) && _labelRenderer.Geometries.TryGetValue(state.Source.ObjectId, out var label) && label.PlaqueRect.Contains(x, y))
                labelCandidates.Add((state.Pose.ObjectId, 0, GetClickPriority(state), 0));
        }
        // A compact plaque may overlap another object: actual marker hits win.
        if (candidates.Count == 0 && RecommendedStationId is { } recommended && OpeningStationLabel.Contains(x, y))
            return (recommended, 0);
        if (candidates.Count == 0 && ChapterSurvey is { } survey && BeaconLabel.Contains(x, y))
            return (BeaconTarget(survey, _mapPresentationSnapshot?.DemoCampaign?.WreckScan), 0);
        if (candidates.Count == 0) candidates.AddRange(labelCandidates);
        if (MapLayers.HasFlag(MapLayerFlags.PointsOfInterest))
            foreach (var point in _poiGeometry)
            {
                var p = _camera.WorldToScreen(point.X, point.Y, _viewportW, _viewportH);
                double distance = double.Hypot(p.X - x, p.Y - y);
                if (distance <= 15) candidates.Add((point.Data.ObjectId, 1, 4, distance));
            }
        if (!IsCtrlDown && MapLayers.HasFlag(MapLayerFlags.Fields))
        {
            var p = _camera.ScreenToWorld(x, y, _viewportW, _viewportH);
            foreach (var field in _fieldGeometry.Where(f => f.Contains(p.Item1, p.Item2))) candidates.Add((field.Data.Id, 2, 5, 0));
        }
        var sorted = candidates.OrderBy(c => c.Priority).ThenBy(c => c.Distance).ThenBy(c => c.Id, StringComparer.Ordinal).ToArray();
        var ids = sorted.Select(c => c.Id).ToArray();
        bool repeat = double.Hypot(x - _selectionCycleX, y - _selectionCycleY) <= 3 && ids.SequenceEqual(_selectionCycle);
        _selectionCycleIndex = repeat && ids.Length > 0 ? (_selectionCycleIndex + 1) % ids.Length : 0;
        _selectionCycle = ids; _selectionCycleX = x; _selectionCycleY = y;
        return sorted.Length == 0 ? (null, -1) : (sorted[_selectionCycleIndex].Id, sorted[_selectionCycleIndex].Kind);
    }

    internal SKRect OpeningStationLabel { get; private set; }
    internal static string BeaconTarget(AuroraSurvey survey, WreckScan? scan) =>
        scan is { ChapterComplete: true, FieldId: { } field } ? field : survey.LocalBeacon.Id;

    internal static bool IsSurveyMarker(AuroraSurvey? survey, WreckScan? scan, string? id) =>
        survey != null && id != null && (id == survey.LocalBeacon.Id || id == scan?.FieldId || id == "AR-SUN" ||
            survey.RevealedBodies.Any(b => b.Id == id));

    internal SKRect BeaconLabel { get; private set; }
    private AuroraSurvey? ChapterSurvey => _mapPresentationSnapshot?.DemoCampaign?.Survey;
    private string? RecommendedStationId => ChapterSurvey?.StationSignal.Id ??
        _mapPresentationSnapshot?.DemoCampaign?.Story?.OpeningInvestigation?.RecommendedStationId;
    private bool IsImportantMapObject(string id) => id == RecommendedStationId || id == ChapterSurvey?.LocalBeacon.Id || id == _selectedObjectId || id == _activeObjectId ||
        id == _mapPresentationSnapshot?.PlayerShipObjectId;
    private bool IsPrimaryMapLabel(string id) => id == RecommendedStationId || id == ChapterSurvey?.LocalBeacon.Id || id == _selectedObjectId ||
        id == _mapPresentationSnapshot?.PlayerShipObjectId;
    private static bool HasSelectableMapLabel(ObjectMotionSnapshot source) => ObjectLabelRenderer.HasSelectableShipLabel(source) ||
        source.RenderObjectType is SpaceObjectType.Station or SpaceObjectType.Asteroid or SpaceObjectType.Planet or SpaceObjectType.Sun;

    private void SetFollowPlayer()
    {
        _zoomTransition.Cancel();
        _isFocusAttachedToPlayer = true;
        UpdateCameraFocusFromPlayer(_renderStates);
    }

    private void ZoomBy(double steps, float x, float y)
    {
        if (_viewportW <= 0 || _viewportH <= 0 || !double.IsFinite(steps)) return;
        double previous = _zoomTransition.TargetPpu(_camera);
        double target = Math.Clamp(previous * Math.Pow(_mapSettings.WheelFactor, Math.Clamp(steps, -32, 32)),
            _mapSettings.MinimumPpu, LocalMaximumPpu);
        if (target == previous) return;
        _zoomTransition.Start(_camera, target, _isFocusAttachedToPlayer ? _viewportW / 2f : x,
            _isFocusAttachedToPlayer ? _viewportH / 2f : y, _mapSettings, _viewportW, _viewportH, LocalMaximumPpu);
        InterfaceLog.Write($"Scale → PPU={target:G6}");
    }

    private void UpdateMapClusters()
    {
        foreach (var cell in _clusterCells.Values)
        {
            cell.Clear();
            _clusterCellPool.Push(cell);
        }
        _mapClusters.Clear(); _clusteredObjectIds.Clear(); _clusterCells.Clear(); _districtOrbitMemberIds.Clear();
        if (_mapPresentationSnapshot?.AiMap is { Bases.IsDefaultOrEmpty: false } ai)
        {
            foreach (var aiBase in ai.Bases) _clusteredObjectIds.Add(aiBase.ObjectId);
            if (_selectedObjectId is { } id && _clusteredObjectIds.Contains(id)) SetSelectedObjectId(null);
        }
        MapDetail = MapDetailPolicy.Resolve(_viewportW, _viewportH, _camera.PixelsPerWorldUnit, MapReferenceSpeed, MapDetail);
        var map = _mapPresentationSnapshot?.ClusterMap;
        if (map is not null && !map.Clusters.IsDefaultOrEmpty)
        {
            foreach (var state in _renderStates)
            {
                var pose = state.Pose;
                if (pose.RenderObjectType != SpaceObjectType.Factory || IsImportantMapObject(pose.ObjectId)) continue;
                const double minimumFactorySeparationPx = 12;
                double separationPx = double.Hypot(state.Source.WorldOffsetX, state.Source.WorldOffsetY) * _camera.PixelsPerWorldUnit;
                if (MapDetail == MapDetailLevel.System || separationPx < minimumFactorySeparationPx)
                    _clusteredObjectIds.Add(pose.ObjectId);
            }
            var poses = _mapPoses.Cluster;
            if (MapDetail == MapDetailLevel.System)
            {
                foreach (var marker in ClusterMapPresentation.DomainMarkersIndexed(map, poses))
                {
                    const double districtSummaryDiameterPx = 220;
                    if (marker.Diameter * _camera.PixelsPerWorldUnit > districtSummaryDiameterPx) continue;
                    _mapClusters.Add(new(marker.X, marker.Y, marker.MemberIds.Length, marker.Bounds, marker.Name, marker.Id, marker.Orbit));
                    foreach (string id in marker.MemberIds)
                    {
                        _districtOrbitMemberIds.Add(id);
                        if (!IsPrimaryMapLabel(id)) _clusteredObjectIds.Add(id);
                    }
                }
                foreach (var state in _renderStates)
                    if (state.Pose.RenderObjectType == SpaceObjectType.Asteroid && !IsImportantMapObject(state.Pose.ObjectId))
                        _clusteredObjectIds.Add(state.Pose.ObjectId);
            }
            else if (MapDetail is MapDetailLevel.Region or MapDetailLevel.Cluster)
            {
                foreach (var marker in ClusterMapPresentation.ResourceMarkersIndexed(map, poses))
                {
                    foreach (string id in marker.MemberIds) if (!IsImportantMapObject(id)) _clusteredObjectIds.Add(id);
                    _mapClusters.Add(new(marker.X, marker.Y, marker.MemberIds.Length, marker.Bounds));
                }
            }
        }
        if (_camera.PixelsPerWorldUnit > _mapSettings.ClusterPpu) return;
        var stations = map?.Stations ?? default;
        if (stations != _indexedStations)
        {
            _stationIds.Clear();
            if (!stations.IsDefaultOrEmpty)
                foreach (var station in stations) _stationIds.Add(station.ObjectId);
            _indexedStations = stations;
        }
        double cellSize = _mapSettings.ClusterCellPixels / _camera.PixelsPerWorldUnit;
        foreach (var state in _renderStates)
        {
            var p = state.Pose;
            if (_clusteredObjectIds.Contains(p.ObjectId) || _stationIds.Contains(p.ObjectId)) continue;
            if (IsImportantMapObject(p.ObjectId) || p.RenderObjectType is SpaceObjectType.Sun or SpaceObjectType.Planet or SpaceObjectType.Factory or SpaceObjectType.Station) continue;
            if (p is { RenderObjectType: SpaceObjectType.NpcShip, RelationToPlayer: PlayerRelation.Enemy }) continue;
            var (sx, sy) = _camera.WorldToScreen(p.X, p.Y, _viewportW, _viewportH);
            if (sx < -40 || sy < -40 || sx > _viewportW + 40 || sy > _viewportH + 40) continue;
            var key = (Math.Floor(p.X / cellSize), Math.Floor(p.Y / cellSize));
            if (!_clusterCells.TryGetValue(key, out var cell))
                _clusterCells[key] = cell = _clusterCellPool.TryPop(out var reused) ? reused : new();
            cell.Add(state);
        }
        foreach (var cell in _clusterCells.Values)
        {
            if (cell.Count < 2) continue;
            MapWorldBounds bounds = new();
            foreach (var state in cell)
            {
                bounds.Include(state.Pose.X, state.Pose.Y);
                _clusteredObjectIds.Add(state.Pose.ObjectId);
            }
            _mapClusters.Add(new(bounds.MinX + (bounds.MaxX - bounds.MinX) / 2,
                bounds.MinY + (bounds.MaxY - bounds.MinY) / 2, cell.Count, bounds));
        }
    }

    private IEnumerable<MapOrbitCurve> VisibleDistrictOrbits()
    {
        foreach (var cluster in _mapClusters)
        {
            if (cluster.Orbit is not { } orbit) continue;
            var (x, y) = _camera.WorldToScreen(cluster.X, cluster.Y, _viewportW, _viewportH);
            if (TacticalMapMarkerPolicy.IsInViewport(x, y, 15, _viewportW, _viewportH))
                yield return orbit;
        }
    }

    private void PrepareMapSummaryLabels()
    {
        _mapSummaryLabels.Clear(); _mapSummaryLabelRects.Clear();
        var available = AvailableMapRect();
        if (available.Width < 32 || available.Height < 24) available = SKRect.Create(_viewportW, _viewportH);
        for (int i = 0; i < _mapClusters.Count; i++)
        {
            var cluster = _mapClusters[i];
            if (cluster.Name is null) continue;
            var (x, y) = _camera.WorldToScreen(cluster.X, cluster.Y, _viewportW, _viewportH);
            if (x < -15 || y < -15 || x > _viewportW + 15 || y > _viewportH + 15) continue;
            string text = ObjectLabelRenderer.FitText(cluster.Name, _panelTextPaint, available.Width - 12);
            float width = _panelTextPaint.MeasureText(text) + 8;
            var desired = SKRect.Create(x - width / 2, y - 36, width, 18);
            if (!ObjectLabelLayout.TryPlace(desired, _mapSummaryLabelRects, available, out var bounds)) continue;
            _mapSummaryLabels.Add(new(i, text, bounds)); _mapSummaryLabelRects.Add(bounds);
        }
    }

    private void DrawMapClusters(SKCanvas canvas)
    {
        _visibleSummaryLabels.Clear();
        foreach (var cluster in _mapClusters)
        {
            var (x, y) = _camera.WorldToScreen(cluster.X, cluster.Y, _viewportW, _viewportH);
            _mapMarkerPaint.Color = TacticalMapPalette.LabelBackground;
            canvas.DrawCircle(x, y, 15, _mapMarkerPaint);
            string count = cluster.Count.ToString(CultureInfo.InvariantCulture);
            canvas.DrawText(count, x - _panelTextPaint.MeasureText(count) / 2, y + 4, _panelTextPaint);
        }
        foreach (var label in _mapSummaryLabels)
        {
            // Explicit target plaques win when a very crowded viewport cannot fit both.
            if (_labelRenderer.Geometries.Values.Any(g => g.PlaqueRect.IntersectsWith(label.Bounds))) continue;
            _mapMarkerPaint.Color = TacticalMapPalette.LabelBackground;
            canvas.DrawRect(label.Bounds, _mapMarkerPaint);
            canvas.DrawText(label.Text, label.Bounds.Left + 4, label.Bounds.Bottom - 4, _panelTextPaint);
            _visibleSummaryLabels.Add(label);
        }
    }

    private bool TryExpandMapCluster(float x, float y)
    {
        if (OpeningStationLabel.Contains(x, y) || BeaconLabel.Contains(x, y)) return false;
        // Visible canonical markers win over aggregates beside their owners.
        if (_renderStates.Any(s => !_clusteredObjectIds.Contains(s.Pose.ObjectId) && MarkerHit(s.Pose.X, s.Pose.Y))) return false;
        if (MapLayers.HasFlag(MapLayerFlags.PointsOfInterest) && _poiGeometry.Any(p => Near(p.X, p.Y))) return false;
        if (_renderStates.Any(s => HasSelectableMapLabel(s.Source) && _labelRenderer.Geometries.TryGetValue(s.Pose.ObjectId, out var g) && g.PlaqueRect.Contains(x, y))) return false;
        for (int i = 0; i < _mapClusters.Count; i++)
        {
            var cluster = _mapClusters[i];
            if (!Near(cluster.X, cluster.Y) && !_visibleSummaryLabels.Any(l => l.ClusterIndex == i && l.Bounds.Contains(x, y))) continue;
            if (cluster.ClusterId is { } id) FitCluster(id); else FitMapBounds(cluster.Bounds);
            return true;
        }
        return false;
        bool Near(double wx, double wy)
        {
            var p = _camera.WorldToScreen(wx, wy, _viewportW, _viewportH);
            return (p.X - x) * (p.X - x) + (p.Y - y) * (p.Y - y) <= 225;
        }
        bool MarkerHit(double wx, double wy)
        {
            var p = _camera.WorldToScreen(wx, wy, _viewportW, _viewportH);
            return double.Hypot(p.X - x, p.Y - y) <= ObjectHitTestRadiusPx;
        }
    }

    internal SKRect AvailableMapRect()
    {
        _mapObstacles.Clear();
        void Add(SKRect r)
        {
            if (r.Width > 0 && r.Height > 0) _mapObstacles.Add(new(r.Left * _uiScale, r.Top * _uiScale, r.Right * _uiScale, r.Bottom * _uiScale));
        }
        Add(_commandsPanel.CaptionRect); Add(_commandsPanel.BodyRect);
        Add(NavigationBounds);
        Add(_objectInfoPanel.CaptionRect); Add(_objectInfoPanel.BodyRect);
        if (_panelVisible) Add(_lastPanelRect);
        Add(_lastScalePanelRect); Add(_lastSpeedPanelRect); Add(_lastMechanicsPanelRect); Add(_mapToolbarRect); Add(_lastGameTimeRect);
        Add(_speedField); Add(_returnRect); Add(_limitRect); Add(_offerBounds);
        Add(TacticalBattleEntryBounds);
        if (_flightCard.Draft != null) { Add(_draftBounds); Add(_quoteBounds); Add(_helpBounds); }
        var hash = new HashCode(); hash.Add(_viewportW); hash.Add(_viewportH);
        foreach (var r in _mapObstacles) hash.Add(r);
        int value = hash.ToHashCode();
        if (value != _freeViewportHash || _freeViewport.IsEmpty)
        {
            _freeViewport = MapViewGeometry.FreeViewport(_viewportW, _viewportH, _mapObstacles, 100, 100);
            if (_freeViewport.IsEmpty)
                _freeViewport = MapViewGeometry.FreeViewport(_viewportW, _viewportH, _mapObstacles);
            _freeViewportHash = value;
        }
        return _freeViewport;
    }

    private void FitMapBounds(MapWorldBounds bounds)
    {
        if (!bounds.HasValue) return;
        _zoomTransition.Cancel(); _isFocusAttachedToPlayer = false; _isPanningMap = false;
        MapViewGeometry.Fit(_camera, bounds, AvailableMapRect(), _viewportW, _viewportH, _mapSettings, LocalMaximumPpu);
        UpdateMapClusters(); RecomputeActiveObjectId();
    }

    internal bool FitBelt(string beltId)
    {
        var belt = _mapPresentationSnapshot?.SolarSystemMap?.Belts.FirstOrDefault(b => b.Id == beltId);
        if (belt is null || _viewportW <= 0 || _viewportH <= 0) return false;
        MapWorldBounds bounds = new();
        bounds.Include(-belt.OuterRadius, -belt.OuterRadius);
        bounds.Include(belt.OuterRadius, belt.OuterRadius);
        _fittedBeltId = belt.Id;
        FitMapBounds(bounds);
        return true;
    }

    internal bool FitCluster(string clusterId)
    {
        var cluster = _mapPresentationSnapshot?.ClusterMap?.Clusters.FirstOrDefault(c => c.Id == clusterId);
        if (cluster is null || _viewportW <= 0 || _viewportH <= 0) return false;
        var bounds = ClusterMapPresentation.BoundsIndexed(cluster, _mapPoses.Cluster);
        if (!bounds.HasValue) return false;
        _fittedClusterId = clusterId;
        FitMapBounds(bounds);
        return true;
    }

    internal bool FocusStation(string stationId)
    {
        if (_viewportW <= 0 || _viewportH <= 0) return false;
        var bounds = ClusterMapPresentation.StationBounds(stationId, _renderStates);
        if (!bounds.HasValue) return false;
        _selectionCycle = []; _selectionCycleIndex = 0;
        _visibleSummaryLabels.Clear();
        if (bounds.MinX != bounds.MaxX || bounds.MinY != bounds.MaxY)
        {
            FitMapBounds(bounds);
            return true;
        }
        _zoomTransition.Cancel(); _isFocusAttachedToPlayer = false; _isPanningMap = false;
        double ppu = LocalMaximumPpu;
        _camera.SetZoom(ppu, _mapSettings.MinimumPpu, ppu);
        var free = AvailableMapRect();
        _camera.SetFocus(bounds.MinX - (free.MidX - _viewportW / 2d) / ppu,
            bounds.MinY - (free.MidY - _viewportH / 2d) / ppu);
        UpdateMapClusters();
        return true;
    }

    private void FitNextBelt()
    {
        if (_mapPresentationSnapshot?.SolarSystemMap is not { } map || map.Belts.IsEmpty) return;
        int index = -1;
        for (int i = 0; i < map.Belts.Length; i++) if (map.Belts[i].Id == _fittedBeltId) index = i;
        FitBelt(map.Belts[(index + 1) % map.Belts.Length].Id);
    }

    private void FitNextCluster()
    {
        if (_mapPresentationSnapshot?.ClusterMap is not { } map || map.Clusters.IsDefaultOrEmpty) return;
        int index = -1;
        for (int i = 0; i < map.Clusters.Length; i++) if (map.Clusters[i].Id == _fittedClusterId) index = i;
        FitCluster(map.Clusters[(index + 1) % map.Clusters.Length].Id);
    }

    private (FlightRequest Request, int Index)? MapRoute
    {
        get
        {
            if (_flightCard.Draft is { Points.IsDefaultOrEmpty: false } draft) return (draft, 0);
            return _buffer.Latest?.Snapshot.Flight is
                { Status: FlightStatus.Running or FlightStatus.Paused, Request.Mode: FlightModes.Route } route &&
                (uint)route.Index < (uint)route.Request.Points.Length ? (route.Request, route.Index) : null;
        }
    }

    private (double X, double Y)? RoutePosition(FlightPoint point)
    {
        if (point.X is double x && point.Y is double y) return (x, y);
        return FindRenderStateById(point.ObjectId)?.Predicted is { } target ? (target.X, target.Y) : null;
    }

    internal bool FitMapView(MapFitMode mode)
    {
        var ship = FindPlayerShip(_renderStates)?.Predicted;
        if (ship is null) return false;
        MapWorldBounds bounds = new();
        bounds.Include(ship.X, ship.Y);
        if (mode == MapFitMode.System)
        {
            if (_mapPresentationSnapshot?.SolarSystemMap is { } system)
            {
                bounds.Include(-system.SystemRadius, -system.SystemRadius);
                bounds.Include(system.SystemRadius, system.SystemRadius);
                FitMapBounds(bounds);
                return true;
            }
            // Fit only known celestial/installation metadata; unknown types never become known through map framing.
            var sun = _renderStates.FirstOrDefault(s => s.Pose.RenderObjectType == SpaceObjectType.Sun).Predicted;
            double radius = 0;
            foreach (var s in _renderStates)
            {
                var p = s.Pose;
                if (p.RenderObjectType is not (SpaceObjectType.Sun or SpaceObjectType.Planet or SpaceObjectType.Station)) continue;
                bounds.Include(p.X, p.Y);
                if (sun is not null && p.RenderObjectType == SpaceObjectType.Planet)
                    radius = Math.Max(radius, Math.Sqrt(Math.Pow(p.X - sun.X, 2) + Math.Pow(p.Y - sun.Y, 2)));
            }
            if (sun is not null && radius > 0)
            {
                bounds.Include(sun.X - radius * 1.1, sun.Y - radius * 1.1);
                bounds.Include(sun.X + radius * 1.1, sun.Y + radius * 1.1);
            }
        }
        else if (mode == MapFitMode.Route)
        {
            if (MapRoute is { } route)
            {
                foreach (var point in route.Request.Points.AsSpan(route.Index..))
                    if (RoutePosition(point) is { } position) bounds.Include(position.X, position.Y);
                if (_dashboardLine is { } line && _proposal == null)
                    foreach (var p in line.Points) bounds.Include(p.X, p.Y);
            }
            else
            {
                if (ship.NavigationTargetX is null || ship.NavigationTargetY is null) return false;
                foreach (var p in _navigationTrajectoryProjector.ProjectInto(ship, _futureTrajectoryPoints)) bounds.Include(p.X, p.Y);
                bounds.Include(ship.NavigationTargetX.Value, ship.NavigationTargetY.Value);
            }
        }
        else
        {
            var target = _renderStates.FirstOrDefault(s => s.Pose.ObjectId == _selectedObjectId).Predicted;
            if (target is not null && target.ObjectId != ship.ObjectId) bounds.Include(target.X, target.Y);
            else if (MapRoute is { } route && RoutePosition(route.Request.Points[route.Index]) is { } next)
                bounds.Include(next.X, next.Y);
            else if (ship.NavigationTargetX is { } x && ship.NavigationTargetY is { } y) bounds.Include(x, y);
            else return false;
        }
        FitMapBounds(bounds);
        return true;
    }

    internal readonly List<string> OffscreenMarkerIds = new();
    internal static string SignalDistance(double x, double y, double shipX, double shipY) =>
        TacticalMapSettings.FormatDistance(double.Hypot(x - shipX, y - shipY) * 100);

    private void DrawOffscreenTargets(SKCanvas canvas, OpeningInvestigationSnapshot? investigation)
    {
        OffscreenMarkerIds.Clear();
        OpeningStationLabel = BeaconLabel = SKRect.Empty;
        var rect = AvailableMapRect(); rect.Inflate(-18, -18);
        if (rect.Width <= 0 || rect.Height <= 0) return;
        var screenBounds = new SKRect(0, 0, _viewportW, _viewportH);
        var emitted = new HashSet<string>(StringComparer.Ordinal);
        var player = FindPlayerShip(_renderStates);
        var ship = player?.Predicted;
        if (_mapPresentationSnapshot?.DemoCampaign?.Transport?.StationJobs is { } board)
            foreach (var job in board.Obligations)
                if (job.Status == "active" && job.Target is { } goal)
                {
                    string title = Localization.Get(goal.NameKey);
                    if (job.Type == "inspection" && job.Reason == null) title += " · " + Localization.Get("Aurora.Job.inspect") + " (Ctrl+J)";
                    Draw(goal.Id, goal.X, goal.Y, title, storyLayer: 1);
                }
        if (ChapterSurvey is { } survey)
        {
            foreach (var signal in new[] { survey.StationSignal, survey.LocalBeacon })
            {
                string key = signal.Source.ToString();
                if (signal == survey.StationSignal && ship != null && !ship.IsDocked &&
                    double.Hypot(ship.X - signal.X, ship.Y - signal.Y) <= 2000)
                    key = _mapPresentationSnapshot?.DemoCampaign?.Aurora?.Phase == "freeport" ||
                        ship.SpeedKmS <= 1e-6 && Math.Abs(ship.Direction) <= 1e-6 ? "Dock" : "Sync";
                if (signal == survey.LocalBeacon && _mapPresentationSnapshot?.DemoCampaign?.WreckScan is { } scan)
                {
                    if (scan.ChapterComplete && _mapPresentationSnapshot.Objects.FirstOrDefault(o => o.ObjectId == scan.FieldId) is { } field)
                    {
                        Draw(field.ObjectId, field.X, field.Y, Localization.Get("Aurora.Map.Wreck"), storyLayer: 3);
                        continue;
                    }
                    if (scan.Blocker == null) key = "Scan";
                }
                Draw(signal.Id, signal.X, signal.Y, Localization.Get("Aurora.Map." + key),
                    storyLayer: signal == survey.StationSignal ? 2 : 3);
            }
        }
        if (investigation is { } target)
        {
            if (target.NextStepKey != "Aurora.Target")
                Draw("demo-opening-outpost", target.OutpostX, target.OutpostY, Localization.Get("Demo.Opening.Outpost"), storyLayer: 1);
            foreach (var state in _renderStates)
                if (state.Pose.ObjectId == target.RecommendedStationId)
                    Draw(state.Pose.ObjectId, state.Pose.X, state.Pose.Y,
                        Localization.StationHint(target), storyLayer: 2);
        }
        if (player is { } own)
            Draw(own.Pose.ObjectId, own.Pose.X, own.Pose.Y, "World.Panel.PlayerShip", showDistance: false);
        foreach (var state in _renderStates)
            if (!state.IsPlayerShip && IsImportantMapObject(state.Pose.ObjectId) && !_clusteredObjectIds.Contains(state.Pose.ObjectId))
                Draw(state.Pose.ObjectId, state.Pose.X, state.Pose.Y, state.Pose.ObjectId == _selectedObjectId ? "Map.Selected" : "Map.Target");
        if (MapRoute is { } route && RoutePosition(route.Request.Points[route.Index]) is { } next)
            Draw(route.Request.Points[route.Index].ObjectId ?? "navigation-point", next.X, next.Y, "Map.Target");
        else if (ship?.NavigationTargetX is { } tx && ship.NavigationTargetY is { } ty)
            Draw("navigation-point", tx, ty, "Map.Target");

        void Draw(string id, double worldX, double worldY, string labelKey, bool showDistance = true, int storyLayer = 0)
        {
            var (sx, sy) = _camera.WorldToScreen(worldX, worldY, _viewportW, _viewportH);
            if (!emitted.Add(id)) return;
            if ((storyLayer > 0 ? rect : screenBounds).Contains(sx, sy))
            {
                if (storyLayer > 0)
                {
                    using var ring = new SKPaint { Color = TacticalMapPalette.Target, IsAntialias = true, Style = SKPaintStyle.Stroke, StrokeWidth = 2 };
                    double separation = ChapterSurvey is { } chapter && storyLayer is 2 or 3
                        ? double.Hypot(chapter.LocalBeacon.X - chapter.StationSignal.X,
                            chapter.LocalBeacon.Y - chapter.StationSignal.Y) * _camera.PixelsPerWorldUnit
                        : double.PositiveInfinity;
                    float radius = (float)Math.Clamp(separation / 2 - 1, 5, 13);
                    canvas.DrawCircle(sx, sy, radius, ring);
                    if (ChapterSurvey != null && storyLayer is 2 or 3 && ship != null)
                        labelKey += " · " + SignalDistance(worldX, worldY, ship.X, ship.Y);
                    float textWidth = _panelTextPaint.MeasureText(labelKey);
                    float anchor = separation < 32 && storyLayer == 2 ? sx - 17 - textWidth : sx + 17;
                    float left = Math.Clamp(anchor, rect.Left, Math.Max(rect.Left, rect.Right - textWidth));
                    float baseline = sy + (storyLayer == 3 ? 24 : -8);
                    var plaque = SKRect.Create(left, baseline - _panelTextPaint.TextSize,
                        _panelTextPaint.MeasureText(labelKey), _panelTextPaint.TextSize + 4);
                    if (storyLayer == 2) OpeningStationLabel = plaque;
                    if (storyLayer == 3) BeaconLabel = plaque;
                    canvas.DrawText(labelKey, left, baseline, _panelTextPaint);
                }
                return;
            }
            OffscreenMarkerIds.Add(id);
            double dx = sx - rect.MidX, dy = sy - rect.MidY;
            double scale = Math.Min(rect.Width / 2 / Math.Max(.001, Math.Abs(dx)), rect.Height / 2 / Math.Max(.001, Math.Abs(dy)));
            float x = rect.MidX + (float)(dx * scale), y = rect.MidY + (float)(dy * scale);
            float angle = (float)(Math.Atan2(dy, dx) * 180 / Math.PI);
            canvas.Save(); canvas.Translate(x, y); canvas.RotateDegrees(angle);
            _mapMarkerPaint.Color = TacticalMapPalette.Target;
            using var arrow = new SKPath(); arrow.MoveTo(8, 0); arrow.LineTo(-5, -5); arrow.LineTo(-5, 5); arrow.Close();
            canvas.DrawPath(arrow, _mapMarkerPaint); canvas.Restore();
            string text = storyLayer > 0 ? labelKey : Localization.Get(labelKey);
            if (showDistance)
            {
                double meters = ship is null ? 0 : Math.Sqrt(Math.Pow(worldX - ship.X, 2) + Math.Pow(worldY - ship.Y, 2)) * 100;
                text += $" · {TacticalMapSettings.FormatDistance(meters)}";
            }
            float textX = Math.Clamp(x - _panelTextPaint.MeasureText(text) / 2, rect.Left, Math.Max(rect.Left, rect.Right - _panelTextPaint.MeasureText(text)));
            float labelOffset = storyLayer == 2 ? 18 : 0;
            float textY = y < rect.MidY ? y + 22 + labelOffset : y - 12 - labelOffset;
            if (ChapterSurvey != null)
            {
                var bounds = SKRect.Create(textX, textY - _panelTextPaint.TextSize, _panelTextPaint.MeasureText(text), _panelTextPaint.TextSize + 4);
                if (storyLayer == 2) OpeningStationLabel = bounds;
                if (storyLayer == 3) BeaconLabel = bounds;
            }
            canvas.DrawText(text, textX, textY, _panelTextPaint);
        }
    }

    private bool HandleMapToolbarClick(float x, float y)
    {
        for (int i = 0; i < _mapViewButtons.Length; i++)
        {
            if (!_mapViewButtons[i].Contains(x, y)) continue;
            if (i == 0) SetFollowPlayer();
            else if (i < 4) FitMapView((MapFitMode)(i - 1));
            else if (i == 4) RequestTacticalMapSnapshot();
            else if (i == 5 && IsMapViewAvailable(i)) ToggleMapLayer(MapLayerFlags.Orbits);
            else if (i == 6) FitNextBelt();
            else if (i == 7) FitNextCluster();
            else if (i == 11) { if (IsMapViewAvailable(i)) FocusStation(_selectedObjectId!); }
            else if (i >= 8) ToggleMapLayer((MapLayerFlags)(1 << (i - 7)));
            return true;
        }
        return _mapToolbarRect.Contains(x, y);
    }

    private void LayoutTacticalBattleEntry()
    {
        float width = Math.Min(280, _uiViewportW - 2 * PanelMargin);
        float height = Math.Min(26, _uiViewportH - 2 * PanelMargin);
        _tacticalBattleEntry.Enabled = CanOpenTacticalBattle;
        _tacticalBattleEntry.Bounds = CanOpenTacticalBattle && width > 0 && height > 0
            ? SKRect.Create(_uiViewportW - PanelMargin - width, _uiViewportH - PanelMargin - height - _dashboardInset, width, height)
            : SKRect.Empty;
        if (!_tacticalBattleEntry.Bounds.Contains(_uiMouseX, _uiMouseY))
            _tacticalBattleEntry.ResetInput();
    }

    private void DrawTacticalBattleEntry(SKCanvas canvas)
    {
        if (TacticalBattleEntryBounds.IsEmpty) return;
        _tacticalBattleEntry.Label = TacticalBattleHint;
        _tacticalBattleEntry.Tooltip = BattleFormat.Localize("OpenTooltip");
        _tacticalBattleEntry.Draw(canvas);
    }

    private (float LayerHeight, float WrapHeight, int Columns) LayoutMapToolbar()
    {
        bool hasMapLayers = _mapPresentationSnapshot?.AiMap is not null;
        bool hasDetailRow = hasMapLayers || _mapPresentationSnapshot?.SolarSystemMap is not null ||
            _mapPresentationSnapshot?.ClusterMap is not null || _renderStates.Any(s => s.Pose.RenderObjectType == SpaceObjectType.Station);
        float layerRowHeight = hasDetailRow ? 28 : 0;
        float width = Math.Min(640, Math.Max(260, _uiViewportW - 16));
        float left = RightControlLeft(width), top = ComputeScaleSpeedRowY() - 78 - layerRowHeight;
        if (_commandsPanel.BodyRect.Bottom > top - 27)
        {
            left = Math.Max(left, _commandsPanel.BodyRect.Right + 8);
            width = Math.Min(width, _uiViewportW - left - 8);
        }
        int columns = width < 520 ? 4 : PublicDemoProfile.IsAlpha ? 7 : 8;
        float wrappedRowHeight = columns == 4 ? 27 : 0;
        top -= wrappedRowHeight;
        _mapToolbarRect = new(left, top, left + width, top + 74 + layerRowHeight + wrappedRowHeight);
        return (layerRowHeight, wrappedRowHeight, columns);
    }

    private void DrawMapToolbar(SKCanvas canvas, float layerRowHeight, float wrappedRowHeight, int columns)
    {
        bool hasMapLayers = _mapPresentationSnapshot?.AiMap is not null;
        bool hasDetailRow = layerRowHeight > 0;
        float left = _mapToolbarRect.Left, top = _mapToolbarRect.Top, width = _mapToolbarRect.Width;
        TabletopStyle.Panel(canvas, _mapToolbarRect);
        string[] keys = ["Map.Follow", "Map.ShipTarget", "Map.Route", "Map.System", "Map.Snapshot", "Map.Orbits", "Map.Belt", "Map.Cluster"];
        float buttonWidth = (width - 12) / columns;
        for (int i = 0; i < keys.Length; i++)
        {
            if (i == 4 && PublicDemoProfile.IsAlpha)
            {
                _mapViewButtons[i] = SKRect.Empty;
                continue;
            }
            int position = i > 4 && PublicDemoProfile.IsAlpha ? i - 1 : i;
            var r = new SKRect(left + 4 + (position % columns) * buttonWidth, top + 4 + (position / columns) * 27,
                left + 2 + (position % columns + 1) * buttonWidth, top + 27 + (position / columns) * 27);
            _mapViewButtons[i] = r;
            bool enabled = i == 4 ? CanCaptureSnapshot : IsMapViewAvailable(i);
            bool selected = i == 0 && _isFocusAttachedToPlayer || i == 5 && ShowOrbits && enabled;
            string label = Localization.Get(keys[i]) + (i == 4 && !enabled ? "…" : "");
            DrawMapToolbarButton(canvas, r, label, enabled, selected);
        }
        string[] layers = [Localization.Get("Map.Territories"), Localization.Get("Map.Fields"), "POI", Localization.Get("Map.StationLocal")];
        Array.Clear(_mapViewButtons, 8, 4);
        for (int i = 0; hasDetailRow && i < layers.Length; i++)
        {
            if (i < 3 && !hasMapLayers) continue;
            var r = new SKRect(left + 4 + i * (width - 8) / 4, top + 31 + wrappedRowHeight, left + 2 + (i + 1) * (width - 8) / 4, top + 54 + wrappedRowHeight);
            _mapViewButtons[8 + i] = r;
            bool enabled = i < 3 || IsMapViewAvailable(11);
            bool selected = i < 3 && MapLayers.HasFlag((MapLayerFlags)(1 << (i + 1)));
            DrawMapToolbarButton(canvas, r, layers[i], enabled, selected);
        }
        _scaleBtnTextPaint.Color = TabletopStyle.Secondary;
        string scale = $"1 px = {TacticalMapSettings.FormatDistance(100 / _camera.PixelsPerWorldUnit)}";
        canvas.DrawText(scale, left + 8, top + 46 + layerRowHeight + wrappedRowHeight, _panelTextPaint);
        // Ruler uses raw map pixels even though this canvas is in logical UI coordinates.
        double rawLength = Math.Min(120 * _uiScale, width * _uiScale * .24);
        double meters = rawLength / _camera.PixelsPerWorldUnit * 100;
        double power = Math.Pow(10, Math.Floor(Math.Log10(meters)));
        double nice = new[] { 1d, 2, 5 }.LastOrDefault(m => m * power <= meters, 1) * power;
        float rulerWidth = (float)(nice / 100 * _camera.PixelsPerWorldUnit / _uiScale);
        float rx = left + width - rulerWidth - 10, ry = top + 49 + layerRowHeight + wrappedRowHeight;
        _mapMarkerPaint.Color = TacticalMapPalette.Annotation; _mapMarkerPaint.StrokeWidth = 1;
        canvas.DrawLine(rx, ry, rx + rulerWidth, ry, _mapMarkerPaint);
        canvas.DrawLine(rx, ry - 3, rx, ry + 3, _mapMarkerPaint);
        canvas.DrawLine(rx + rulerWidth, ry - 3, rx + rulerWidth, ry + 3, _mapMarkerPaint);
        canvas.DrawText(TacticalMapSettings.FormatDistance(nice), rx + rulerWidth / 2, ry - 5, _scaleBtnTextPaint);
        canvas.DrawText(RulerReferenceText(nice), left + 8, top + 66 + layerRowHeight + wrappedRowHeight, _panelTextPaint);
        int hovered = HitTestScalePanel(_uiMouseX, _uiMouseY);
        if (hovered >= 0)
        {
            string hint = $"{ScaleLabels[hovered]}: 1 px = {TacticalMapSettings.FormatDistance(_mapSettings.MetersPerPixel[hovered])}";
            float hintWidth = _panelTextPaint.MeasureText(hint) + 16;
            var r = new SKRect(_lastScalePanelRect.MidX - hintWidth / 2, top - 26, _lastScalePanelRect.MidX + hintWidth / 2, top - 3);
            TabletopStyle.Field(canvas, r);
            canvas.DrawText(hint, r.Left + 8, r.Bottom - 6, _panelTextPaint);
        }
    }

    private void DrawMapToolbarButton(SKCanvas canvas, SKRect bounds, string label, bool enabled, bool selected)
    {
        var state = enabled ? ButtonState.Normal : ButtonState.Disabled;
        TabletopStyle.Button(canvas, bounds, state, primary: selected);
        _scaleBtnTextPaint.Color = TabletopStyle.ButtonInk(state, primary: selected);
        bounds.Inflate(-4, 0);
        TabletopStyle.Label(canvas, bounds, label, _scaleBtnTextPaint);
    }

    private bool IsMapViewAvailable(int index)
    {
        var ship = FindPlayerShip(_renderStates)?.Predicted;
        if (ship is null) return false;
        return index switch
        {
            1 => (_selectedObjectId is not null && _selectedObjectId != ship.ObjectId) || MapRoute != null || ship.NavigationTargetX is not null,
            2 => MapRoute != null || ship.NavigationTargetX is not null,
            5 => _mapPresentationSnapshot?.SolarSystemMap is not null || _renderStates.Any(s =>
                s.Source.Orbit is not null && s.Pose.RenderObjectType != SpaceObjectType.Factory),
            6 => _mapPresentationSnapshot?.SolarSystemMap?.Belts.Length > 0,
            7 => _mapPresentationSnapshot?.ClusterMap?.Clusters.Length > 0,
            11 => _selectedObjectId is not null && _renderStates.Any(s => s.Pose.ObjectId == _selectedObjectId && s.Pose.RenderObjectType == SpaceObjectType.Station),
            _ => true
        };
    }
}
