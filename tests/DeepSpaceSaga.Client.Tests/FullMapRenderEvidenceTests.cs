using System.Collections.Immutable;
using System.Diagnostics;
using System.Text.Json;
using DeepSpaceSaga.Client.UI;
using DeepSpaceSaga.Client.UI.Screens.GameSession;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine;
using DeepSpaceSaga.Engine.Content;
using DeepSpaceSaga.Engine.Scenario;
using DeepSpaceSaga.Motion;
using SkiaSharp;

namespace DeepSpaceSaga.Client.Tests;

public sealed class FullMapRenderEvidenceTests(Xunit.Abstractions.ITestOutputHelper output)
{
    internal static AuthoritativeSnapshot Maximum()
    {
        var config = EngineContentLoader.LoadSolarSystemGenerationConfig(DefaultSystemContentTests.Settings)!;
        config = config with
        {
            MinPlanets = 7,
            MaxPlanets = 7,
            MinBelts = 5,
            MaxBelts = 5,
            Clusters = config.Clusters! with { MinClusters = 5, MaxClusters = 5, MinStations = 12, MaxStations = 12 },
            Ai = config.Ai! with { MinBases = 4, MaxBases = 4 }
        };
        string path = Path.Combine(AppContext.BaseDirectory, "Scenarios/Default_500/scenario.json");
        using var engine = SimulationEngine.CreateFromScenarioFile(DefaultSystemContentTests.Settings, path);
        var source = ScenarioLoader.LoadFromFile(path);
        engine.LoadScenario(source with { GameState = source.GameState with { MasterSeed = 1, CurrentSpeed = "Speed0" } }, generation: config);
        return engine.CaptureSnapshot();
    }

    [Theory]
    [InlineData(SimulationSpeed.Speed0)]
    [InlineData(SimulationSpeed.Speed1)]
    public async Task RenderNeverCallsSession(SimulationSpeed speed)
    {
        long clock = 0;
        var connection = new ThrowingConnection();
        await using var handle = new GameSessionHandle(connection, new SnapshotBuffer(() => clock));
        var snapshot = Maximum() with { CurrentSpeed = speed };
        handle.Buffer.Update(snapshot);
        var screen = new GameSessionScreen(handle.Buffer, new LinearMotionPredictor(), handle, timestampProvider: () => clock);
        using var bitmap = new SKBitmap(1280, 720); using var canvas = new SKCanvas(bitmap);
        screen.Render(canvas, 1280, 720); screen.FitMapView(MapFitMode.System);
        var poi = screen.MapViewButtonRects[10];
        screen.OnMouseDown(poi.MidX, poi.MidY); screen.OnMouseUp(poi.MidX, poi.MidY);
        Assert.Equal(MapLayerFlags.All, screen.MapLayers);
        void DrawFrame()
        {
            clock += Stopwatch.Frequency / 80;
            screen.Render(canvas, 1280, 720);
        }
        bool extended = Environment.GetEnvironmentVariable("DSS_MAP_RASTER_BENCHMARK") == "1";
        int warmupFrames = extended ? 120 : 20;
        for (int i = 0; i < warmupFrames; i++) DrawFrame();
        var stages = new List<(string Stage, long Allocated)>(32);
        long previous = GC.GetAllocatedBytesForCurrentThread();
        screen.RenderStageCompleted = stage =>
        {
            long current = GC.GetAllocatedBytesForCurrentThread();
            stages.Add((stage, current - previous));
            previous = current;
        };
        DrawFrame();
        screen.RenderStageCompleted = null;
        stages.Add(("remaining", GC.GetAllocatedBytesForCurrentThread() - previous));
        output.WriteLine("Managed bytes by stage: " + string.Join(", ", stages.Select(s => $"{s.Stage}={s.Allocated}")));
        var warmedPoses = screen.RenderStates.Select(s => s.Pose).ToArray();
        long[] durations = new long[extended ? 600 : 100];
        long allocated = GC.GetAllocatedBytesForCurrentThread();
        for (int i = 0; i < durations.Length; i++)
        {
            long start = Stopwatch.GetTimestamp();
            DrawFrame();
            durations[i] = Stopwatch.GetTimestamp() - start;
        }
        allocated = GC.GetAllocatedBytesForCurrentThread() - allocated;
        Array.Sort(durations);
        if (extended)
        {
            string digest = Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(bitmap.Bytes));
            output.WriteLine($"Final raster SHA-256: {digest}");
            var samples = screen.CaptureFrameProfile().Frames.TakeLast(durations.Length).ToArray();
            var tail = samples.OrderByDescending(s => s.RenderCpuMs).Take(6).ToArray();
            output.WriteLine($"Mean stage times of the six slowest draws (ms): coordinates={tail.Average(s => s.Stages.CoordinatesAndHitTestMs):F3}, " +
                $"grid={tail.Average(s => s.Stages.GridMs):F3}, trails={tail.Average(s => s.Stages.TrailsMs):F3}, " +
                $"forecasts={tail.Average(s => s.Stages.ForecastsMs):F3}, markers={tail.Average(s => s.Stages.MarkersAndLabelsMs):F3}, " +
                $"commands={tail.Average(s => s.Stages.CommandPanelMs):F3}, panels={tail.Average(s => s.Stages.InfoPanelsMs):F3}.");
        }
        double Percentile(int percent) => Stopwatch.GetElapsedTime(0, durations[durations.Length * percent / 100 - 1]).TotalMilliseconds;
        output.WriteLine($"Raster 1280x720, {speed}, all layers, {snapshot.Objects.Length} objects, {durations.Length} frames: " +
            $"{allocated / durations.Length} managed B/frame, P50 {Percentile(50):F3} ms, P99 {Percentile(99):F3} ms.");
        if (speed != SimulationSpeed.Speed0)
            Assert.Contains(screen.RenderStates.Zip(warmedPoses), p => p.First.Pose.X != p.Second.X || p.First.Pose.Y != p.Second.Y);
        var predictor = new LinearMotionPredictor();
        var orbiting = screen.RenderStates.Where(s => s.Source.Orbit is not null).ToArray();
        Assert.NotEmpty(orbiting);
        Assert.All(orbiting, state => Assert.Equal(predictor.Predict(state.Source, handle.Buffer.EffectivePredictionDeltaMs), state.Predicted));
        Assert.Equal(0, connection.Calls); Assert.Null(handle.Failure);
        var changed = snapshot with { SolarSystemMap = snapshot.SolarSystemMap! with { Belts = snapshot.SolarSystemMap!.Belts.Select(b => b with { DecorationSamples = 1 }).ToImmutableArray() } };
        handle.Buffer.Update(changed with { SnapshotSequence = snapshot.SnapshotSequence + 1 });
        screen.Render(canvas, 1280, 720);
        Assert.Equal(snapshot.Objects.Length, handle.Buffer.Latest!.Snapshot.Objects.Length); Assert.Equal(0, connection.Calls);
    }

    [Fact]
    public void FrameIndexReusesStorageAndReplacesPredictedPositions()
    {
        var star = new ObjectMotionSnapshot("sun", 0, 0, 0, 0, RenderObjectType: SpaceObjectType.Sun);
        var station = new ObjectMotionSnapshot("Station", 1, 2, 3, 4);
        var states = new List<ObjectRenderState> { new(star, star, false), new(station, station, false) };
        var index = new FrameMapPoses();
        index.Update(states, cluster: true, ai: true);
        long allocated = GC.GetAllocatedBytesForCurrentThread();
        for (int i = 0; i < 100; i++)
        {
            states[1] = new(station, new RenderMotion(station, i, -i, 4), false);
            index.Update(states, cluster: true, ai: true);
        }
        Assert.Equal(0L, GC.GetAllocatedBytesForCurrentThread() - allocated);
        Assert.Equal((99d, -99d), (index.Cluster["Station"].X, index.Ai["station"].Y));
        Assert.False(index.Cluster.ContainsKey("station"));
        Assert.Equal(star.ObjectId, index.Sun?.ObjectId);
        states.RemoveAt(0);
        index.Update(states, cluster: false, ai: true);
        Assert.Empty(index.Cluster);
        Assert.False(index.Ai.ContainsKey("sun"));
        Assert.Null(index.Sun);
        index.Update(states, cluster: false, ai: false);
        Assert.Empty(index.Ai);
    }

    [Fact]
    public void FullMapInteractionMatrix()
    {
        var snapshot = Maximum();
        foreach (int width in new[] { 1280, 1920 }) foreach (float scale in new[] { 1f, 1.2f, 1.5f })
        {
            int height = width * 9 / 16; var buffer = new SnapshotBuffer(); buffer.Update(snapshot);
            var screen = new GameSessionScreen(buffer, new LinearMotionPredictor(), uiScale: scale);
            using var bitmap = new SKBitmap(width, height); using var canvas = new SKCanvas(bitmap);
            void Render() => screen.Render(canvas, width, height);
            Render(); Assert.True(screen.FitMapView(MapFitMode.System)); Render();
            Assert.True(screen.FitCluster(snapshot.ClusterMap!.StartClusterId)); Render();
            Assert.True(screen.FitMapView(MapFitMode.System)); Render();
            void Pick(double x, double y, Func<bool> selected)
            {
                float sx = (float)(width / 2d + (x - screen.CameraFocusX) * screen.CameraPixelsPerWorldUnit);
                float sy = (float)(height / 2d + (y - screen.CameraFocusY) * screen.CameraPixelsPerWorldUnit);
                for (int i = 0; i < 64 && !selected(); i++) { screen.OnMouseDown(sx, sy); screen.OnMouseUp(sx, sy); Render(); }
                Assert.True(selected(), $"width={width};scale={scale};point={sx},{sy};selected={screen.SelectedObjectId};field={screen.SelectedFieldId};poi={screen.SelectedPoiId}");
            }
            Assert.All(snapshot.AiMap!.Bases, b => Assert.Contains(b.ObjectId, screen.AggregatedMapObjectIds));
            string stationId = snapshot.ClusterMap.Stations[0].ObjectId;
            Assert.True(screen.FocusStation(stationId)); Render();
            var station = screen.RenderStates.First(s => s.Pose.ObjectId == stationId).Pose;
            Pick(station.X, station.Y, () => screen.SelectedObjectId == stationId);
            Assert.False(screen.MapToolbarRect.IntersectsWith(screen.ObjectInfoPanel.BodyRect), $"Toolbar/info overlap: {width}, UI{scale}");
            var body = screen.ObjectInfoPanel.RowBodyRects[1];
            // At large UI scales only the caption fits. A zero-height body ends outside the panel.
            if (body.Height <= 0) body = screen.ObjectInfoPanel.RowCaptionRects[1];
            Assert.True(body.Height > 0 && body.Width > 0);
            double beforeZoom = screen.CameraPixelsPerWorldUnit;
            screen.OnMouseWheel(body.MidX * scale, body.MidY * scale, -1);
            // Current point NPC info is compact; long-content scrolling is covered by HostileSelectedInfoTests.
            Assert.True(beforeZoom == screen.CameraPixelsPerWorldUnit,
                $"width={width};scale={scale};body={body};info={screen.ObjectInfoPanel.BodyRect};before={beforeZoom};after={screen.CameraPixelsPerWorldUnit}");
            screen.OnMouseWheel(body.MidX * scale, body.MidY * scale, 1);
            Assert.True(screen.FitMapView(MapFitMode.System)); Render();
            var poiButton = screen.MapViewButtonRects[10];
            screen.OnMouseDown(poiButton.MidX * scale, poiButton.MidY * scale); screen.OnMouseUp(poiButton.MidX * scale, poiButton.MidY * scale); Render();
            Assert.Equal(MapLayerFlags.All, screen.MapLayers);
            var fields = EnvironmentFieldRenderer.Resolve(snapshot, screen.RenderStates.Select(s => s.Predicted), snapshot.MotionTimeMs);
            var field = fields.First(f => f.Data.Kind == "Radiation");
            Pick(field.X + field.Data.OuterRadius * .5, field.Y, () => screen.SelectedFieldId == field.Data.Id);
            var poi = AiMapPresentation.Points(snapshot, screen.RenderStates.Select(s => s.Predicted), snapshot.MotionTimeMs)[0];
            Pick(poi.X, poi.Y, () => screen.SelectedPoiId == poi.Data.ObjectId);
            foreach (int i in new[] { 5, 8, 9, 10 }) { var r = screen.MapViewButtonRects[i]; screen.OnMouseDown(r.MidX * scale, r.MidY * scale); screen.OnMouseUp(r.MidX * scale, r.MidY * scale); }
            Assert.Equal((MapLayerFlags)0, screen.MapLayers); Assert.Null(screen.SelectedPoiId); Assert.Null(screen.SelectedFieldId);
            screen.OnMouseMove(1190, 650); Render();
            var close = screen.LastCloseRect; screen.OnMouseDown(close.MidX * scale, close.MidY * scale); screen.OnMouseUp(close.MidX * scale, close.MidY * scale);
            Assert.False(screen.IsPanelVisible);
            screen.SetUiScale(scale == 1 ? 1.5f : 1); screen.Render(canvas, width - 100, height - 50);
            Assert.Equal(snapshot.Objects.Length, buffer.Latest!.Snapshot.Objects.Length);
        }
    }

    [Fact]
    public void FrameReportIdentifiesActualMap()
    {
        var snapshot = Maximum(); string path = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".json");
        try
        {
            var context = new MapFrameContext(1280, 720, true, 100, "test GPU", "test GL", 1.5f, "Speed0", 1, 1,
                7, 5, snapshot.Objects.Length, .001, snapshot.AiMap!.Bases[0].ObjectId, MapFrameCounts.From(snapshot), "All", 300000, 1000, "field", "poi");
            var evidence = new MapFrameEvidence(path); long ticks = Stopwatch.Frequency;
            for (int i = 0; i < 720; i++) { ticks += Stopwatch.Frequency / 100; evidence.Record(ticks, 2, context); }
            using var doc = JsonDocument.Parse(File.ReadAllText(path)); var c = doc.RootElement.GetProperty("context");
            Assert.Equal("All", c.GetProperty("Layers").GetString()); Assert.Equal(1000, c.GetProperty("MotionEpochMs").GetInt64());
            Assert.Equal(300000, c.GetProperty("CalendarEpochMs").GetInt64());
            var counts = c.GetProperty("MapCounts");
            Assert.Equal(snapshot.Objects.Length, counts.GetProperty("Entities").GetInt32()); Assert.Equal(60, counts.GetProperty("HumanStations").GetInt32());
            Assert.Equal(4, counts.GetProperty("AiBases").GetInt32()); Assert.Equal(5, counts.GetProperty("Fields").GetInt32()); Assert.Equal(2, counts.GetProperty("PointsOfInterest").GetInt32());
            Assert.Contains("not measured", doc.RootElement.GetProperty("timingDefinition").GetString());
        }
        finally { File.Delete(path); }
    }

    private sealed class ThrowingConnection : IGameSessionConnection
    {
        public int Calls;
        private Exception Unexpected() { Interlocked.Increment(ref Calls); return new InvalidOperationException("Render called session"); }
        public ValueTask SendCommandAsync(PlayerCommand command, CancellationToken cancellationToken = default) => throw Unexpected();
        public ValueTask SendDialogueCommandAsync(DialogueCommand command, CancellationToken cancellationToken = default) => throw Unexpected();
        public ValueTask SetSimulationSpeedAsync(SimulationSpeed speed, CancellationToken cancellationToken = default) => throw Unexpected();
        public ValueTask SetObjectInteractionStateAsync(string? activeObjectId, string? selectedObjectId, CancellationToken cancellationToken = default) => throw Unexpected();
        public ValueTask<TradeQuoteSnapshot> GetTradeQuoteAsync(TradeQuoteRequest request, CancellationToken cancellationToken = default) => throw Unexpected();
        public ValueTask SaveAsync(string slotId, CancellationToken cancellationToken = default) => throw Unexpected();
        public ValueTask DisposeAsync() => ValueTask.CompletedTask;
        public async IAsyncEnumerable<AuthoritativeSnapshot> ReadSnapshotsAsync([System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken cancellationToken = default) { await Task.Delay(Timeout.Infinite, cancellationToken); yield break; }
    }
}
