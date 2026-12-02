using DeepSpaceSaga.Contracts;
using SkiaSharp;

namespace DeepSpaceSaga.Client.UI.Screens.GameSession;

internal readonly record struct MapOrbitCurve(double Major, double Minor, double X, double Y);

internal sealed class SolarSystemLayerRenderer
{
    private const double OrbitMergeDistancePx = 2;
    private static IEnumerable<MapOrbitCurve> VisibleOrbits(
        IReadOnlyList<ObjectRenderState> objects, IReadOnlySet<string>? hidden, CameraState camera, int width, int height,
        IEnumerable<MapOrbitCurve>? districtOrbits, IReadOnlySet<string>? districtMembers)
    {
        var curves = new List<MapOrbitCurve>();
        double mergeDistance = OrbitMergeDistancePx / camera.PixelsPerWorldUnit;
        double halfWidth = width / (2 * camera.PixelsPerWorldUnit);
        double halfHeight = height / (2 * camera.PixelsPerWorldUnit);
        foreach (var orbit in districtOrbits ?? [])
        {
            if (curves.Any(drawn => AreClose(drawn, orbit, camera, halfWidth, halfHeight, mergeDistance))) continue;
            curves.Add(orbit);
            yield return orbit;
        }
        // Prefer district and station curves when other orbits coincide on screen.
        for (int pass = 0; pass < 2; pass++)
        foreach (var state in objects)
        {
            var pose = state.Pose;
            if ((pose.RenderObjectType == SpaceObjectType.Station) != (pass == 0)) continue;
            if (state.Source.Orbit is not { } orbit || hidden?.Contains(pose.ObjectId) == true ||
                pose.RenderObjectType == SpaceObjectType.Factory || districtMembers?.Contains(pose.ObjectId) == true) continue;

            var (sx, sy) = camera.WorldToScreen(pose.X, pose.Y, width, height);
            float markerRadius = TacticalMapMarkerPolicy.GetMarkerRadiusPx(state.IsPlayerShip ? SpaceObjectType.PlayerShip : pose.RenderObjectType);
            if (!TacticalMapMarkerPolicy.IsInViewport(sx, sy, markerRadius, width, height)) continue;

            var curve = new MapOrbitCurve(orbit.SemiMajorAxis, orbit.SemiMinorAxis, state.Source.WorldOffsetX, state.Source.WorldOffsetY);
            bool merged = false;
            foreach (var drawn in curves)
            {
                if (!AreClose(drawn, curve, camera, halfWidth, halfHeight, mergeDistance)) continue;
                merged = true;
                break;
            }
            if (merged) continue;
            curves.Add(curve);
            yield return curve;
        }
    }

    private static bool AreClose(MapOrbitCurve first, MapOrbitCurve second, CameraState camera,
        double halfWidth, double halfHeight, double mergeDistance)
    {
        double dx = first.X - second.X, dy = first.Y - second.Y;
        double centerDistance = double.Hypot(dx, dy);
        double majorDifference = Math.Abs(first.Major - second.Major);
        if (centerDistance + Math.Max(majorDifference, Math.Abs(first.Minor - second.Minor)) <= mergeDistance)
            return true;

        if (first.Major != first.Minor || second.Major != second.Minor || majorDifference > centerDistance + mergeDistance)
            return false;

        // For circles, the difference of squared distances to their outlines is affine in the
        // sample position. Bound it over the viewport so parallel local arcs can merge, while
        // arcs that only cross at one point stay separate.
        double sumRadii = first.Major + second.Major;
        double minimumDenominator = sumRadii - centerDistance;
        if (minimumDenominator <= 0) return false;
        double differenceAtCenter = (first.Major - second.Major) * sumRadii + dx * dx + dy * dy +
            2 * ((camera.FocusX - first.X) * dx + (camera.FocusY - first.Y) * dy);
        double maximumDifference = Math.Abs(differenceAtCenter) + 2 * (Math.Abs(dx) * halfWidth + Math.Abs(dy) * halfHeight);
        return maximumDifference <= mergeDistance * minimumDenominator;
    }

    internal void Draw(SKCanvas canvas, SolarSystemMapSnapshot? map, CameraState camera, SKRect viewport, bool showOrbits = true,
        IReadOnlyList<ObjectRenderState>? objects = null, IReadOnlySet<string>? hidden = null,
        IEnumerable<MapOrbitCurve>? districtOrbits = null, IReadOnlySet<string>? districtMembers = null)
    {
        if (map is null && (!showOrbits || objects is null)) return;
        double ppu = camera.PixelsPerWorldUnit;
        double cx = viewport.Width / 2d - camera.FocusX * ppu;
        double cy = viewport.Height / 2d - camera.FocusY * ppu;
        using var paint = new SKPaint { IsAntialias = true, Style = SKPaintStyle.Stroke, StrokeWidth = 1 };
        using var visibleArc = new SKPath();
        canvas.Save();
        canvas.ClipRect(viewport);
        paint.Color = new SKColor(169, 150, 133, 31);
        if (map is not null)
        {
            PrepareMap(map);
            foreach (var belt in map.Belts)
            {
                Ellipse(cx, cy, belt.InnerRadius * ppu, belt.InnerRadius * ppu);
                Ellipse(cx, cy, belt.OuterRadius * ppu, belt.OuterRadius * ppu);
                DrawDecoration(canvas, belt, camera, viewport);
            }
        }
        paint.Color = new SKColor(127, 169, 199, 51);
        if (showOrbits && objects is not null)
            foreach (var orbit in VisibleOrbits(objects, hidden, camera, (int)viewport.Width, (int)viewport.Height, districtOrbits, districtMembers))
                Ellipse(cx + orbit.X * ppu, cy + orbit.Y * ppu, orbit.Major * ppu, orbit.Minor * ppu);
        paint.Color = SpaceMapColorResolver.SunColor;
        paint.StrokeWidth = 2;
        if (map is not null && viewport.Contains((float)cx, (float)cy)) canvas.DrawCircle((float)cx, (float)cy, 8, paint);
        canvas.Restore();

        void Ellipse(double x, double y, double a, double b)
        {
            if (!double.IsFinite(a) || !double.IsFinite(b) || a <= 0 || b <= 0) return;
            if (Math.Max(a, b) <= 4 * Math.Max(viewport.Width, viewport.Height))
                canvas.DrawOval((float)x, (float)y, (float)a, (float)b, paint);
            else
            {
                // Huge analytic ovals generate viewport-sized GPU coverage even
                // when only a tiny arc is visible. Bound geometry before submission.
                var expanded = viewport; expanded.Inflate(2, 2);
                BuildVisibleEllipse(x, y, a, b, expanded, visibleArc);
                if (!visibleArc.IsEmpty) canvas.DrawPath(visibleArc, paint);
            }
        }
    }

    internal static void BuildVisibleEllipse(double cx, double cy, double a, double b, SKRect viewport, SKPath path)
    {
        path.Rewind();
        if (!double.IsFinite(cx) || !double.IsFinite(cy) || !double.IsFinite(a) || !double.IsFinite(b) || a <= 0 || b <= 0) return;
        Span<double> cuts = stackalloc double[10];
        int count = 0;
        cuts[count++] = 0; cuts[count++] = Math.Tau;
        AddX((viewport.Left - cx) / a, cuts, ref count); AddX((viewport.Right - cx) / a, cuts, ref count);
        AddY((viewport.Top - cy) / b, cuts, ref count); AddY((viewport.Bottom - cy) / b, cuts, ref count);
        cuts[..count].Sort();
        // Chord deviation is bounded by max(a,b) * angleStep^2 / 8 <= 0.25 pixel.
        double step = Math.Sqrt(2 / Math.Max(a, b));
        for (int i = 1; i < count; i++)
        {
            double from = cuts[i - 1], to = cuts[i], middle = (from + to) / 2;
            double x = cx + a * Math.Cos(middle), y = cy + b * Math.Sin(middle);
            if (to <= from || x < viewport.Left || x > viewport.Right || y < viewport.Top || y > viewport.Bottom) continue;
            int segments = (int)Math.Clamp(Math.Ceiling((to - from) / step), 1, 4096);
            path.MoveTo((float)(cx + a * Math.Cos(from)), (float)(cy + b * Math.Sin(from)));
            for (int j = 1; j <= segments; j++)
            {
                double angle = from + (to - from) * j / segments;
                path.LineTo((float)(cx + a * Math.Cos(angle)), (float)(cy + b * Math.Sin(angle)));
            }
        }

        static void AddX(double v, Span<double> cuts, ref int count)
        {
            if (v < -1 || v > 1) return;
            double angle = Math.Acos(v);
            cuts[count++] = angle; cuts[count++] = Math.Tau - angle;
        }
        static void AddY(double v, Span<double> cuts, ref int count)
        {
            if (v < -1 || v > 1) return;
            double angle = Math.Asin(v);
            cuts[count++] = (angle + Math.Tau) % Math.Tau;
            cuts[count++] = (Math.PI - angle + Math.Tau) % Math.Tau;
        }
    }

    private readonly Dictionary<(BeltMapData Belt, int Lod), (double X, double Y)[]> _decoration = new();
    private SolarSystemMapSnapshot? _map;
    internal int CachedPatterns => _decoration.Count;

    private void PrepareMap(SolarSystemMapSnapshot map)
    {
        if (ReferenceEquals(map, _map)) return;
        foreach (var key in _decoration.Keys.Where(k => !map.Belts.Contains(k.Belt)).ToArray()) _decoration.Remove(key);
        _map = map;
    }

    private readonly SKPoint[] _beltPoints = new SKPoint[128];

    private void DrawDecoration(SKCanvas canvas, BeltMapData belt, CameraState camera, SKRect viewport)
    {
        int lod = (belt.OuterRadius - belt.InnerRadius) * camera.PixelsPerWorldUnit < 12 ? 0 : 1;
        var samples = Decoration(belt, lod);
        using var paint = new SKPaint { IsAntialias = false, Color = new SKColor(169, 150, 133, 31), StrokeWidth = 1 };
        int used = 0;
        foreach (var (x, y) in samples)
        {
            var (sx, sy) = camera.WorldToScreen(x, y, (int)viewport.Width, (int)viewport.Height);
            if (!viewport.Contains(sx, sy)) continue;
            _beltPoints[used++] = new(sx, sy);
            if (used != _beltPoints.Length) continue;
            canvas.DrawPoints(SKPointMode.Points, _beltPoints, paint);
            used = 0;
        }
        for (int i = 0; i < used; i++) canvas.DrawPoint(_beltPoints[i], paint);
    }

    internal (double X, double Y)[] Decoration(BeltMapData belt, int lod)
    {
        if (_decoration.TryGetValue((belt, lod), out var cached)) return cached;
        // A bounded visual sample budget cannot allocate arbitrary entity-sized worlds.
        int count = Math.Min(Math.Max(0, belt.DecorationSamples), 65536) / (lod == 0 ? 4 : 1);
        var points = new (double X, double Y)[count];
        ulong state = belt.DecorationSeed;
        double Next()
        {
            unchecked
            {
                ulong z = (state += 0x9E3779B97F4A7C15UL);
                z = (z ^ (z >> 30)) * 0xBF58476D1CE4E5B9UL;
                z = (z ^ (z >> 27)) * 0x94D049BB133111EBUL;
                return ((z ^ (z >> 31)) >> 11) * (1.0 / 9007199254740992.0);
            }
        }
        double rotation = Next() * Math.Tau;
        for (int i = 0; i < count; i++)
        {
            double angle = rotation + (i % 5) * Math.Tau / 5 + Next() * 0.7;
            double radius = belt.InnerRadius + (belt.OuterRadius - belt.InnerRadius) * Next();
            points[i] = (radius * Math.Sin(angle), -radius * Math.Cos(angle));
        }
        _decoration[(belt, lod)] = points;
        return points;
    }

    internal static SKColor PlanetColor(string? kind) => kind switch
    {
        "Icy" => new(159, 197, 214, 230),
        "Gas" => new(213, 180, 151, 230),
        _ => SpaceMapColorResolver.PlanetColor
    };

    internal static void DrawPlanet(SKCanvas canvas, PlanetMapData planet, double x, double y,
        CameraState camera, int width, int height)
    {
        var (sx, sy) = camera.WorldToScreen(x, y, width, height);
        float radius = (float)Math.Clamp(planet.VisualRadius * camera.PixelsPerWorldUnit, 16, 24);
        if (sx < -radius || sy < -radius || sx > width + radius || sy > height + radius) return;
        using var paint = new SKPaint
        {
            IsAntialias = true,
            Style = SKPaintStyle.Stroke,
            StrokeWidth = 2,
            Color = PlanetColor(planet.Kind)
        };
        canvas.DrawCircle(sx, sy, radius, paint);
        if (planet.Kind == "Gas") canvas.DrawOval(sx, sy, radius * 1.5f, radius * 0.35f, paint);
        if (planet.Kind == "Icy") canvas.DrawLine(sx - radius, sy, sx + radius, sy, paint);
    }
}
