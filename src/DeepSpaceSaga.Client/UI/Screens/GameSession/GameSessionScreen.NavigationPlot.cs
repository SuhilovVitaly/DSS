using DeepSpaceSaga.Client.UI.Controls;
using DeepSpaceSaga.Contracts;
using SkiaSharp;

namespace DeepSpaceSaga.Client.UI.Screens.GameSession;

public sealed partial class GameSessionScreen
{
    private NavigationTrajectoryProjector.RouteLine? _dashboardLine;
    private readonly List<FutureTrajectoryPoint> _dashboardDrift = new();

    private string? DashboardContactId => _dashboardLine?.Final.Request is { Mode: FlightModes.Route } request &&
        !request.Points.IsDefaultOrEmpty ? request.Points[^1].ObjectId : _dashboardLine?.Final.TargetId;

    internal long? NavigationEtaMs => _dashboardLine != null &&
        (DashboardContactId == null || DashboardContactId == SelectedNavigationMotion()?.ObjectId) &&
        _flightCard.Active?.Status != FlightStatus.Paused
        ? _dashboardLine.Leg?.Ms ?? _dashboardLine.JoinMs : null;

    private SKShader? DrawPlotSweep(SKCanvas canvas, SKRect plot, long uiTimeMs)
    {
        const int passMs = 2000, pauseMs = 2000;
        long elapsed = uiTimeMs % (passMs + pauseMs);
        if (elapsed >= passMs || _buffer.CurrentSpeed == SimulationSpeed.Speed0) return null;

        float x = plot.Left + plot.Width * elapsed / passMs;
        var cyan = new SKColor(0x72, 0xE5, 0xFF);
        using var glow = SKShader.CreateLinearGradient(new(x - 24, 0), new(x, 0),
            [cyan.WithAlpha(0), cyan.WithAlpha(52)], null, SKShaderTileMode.Clamp);
        using var beam = new SKPaint { Shader = glow, IsAntialias = true };
        canvas.DrawRect(x - 24, plot.Top, 24, plot.Height, beam);
        beam.Shader = null;
        beam.Color = cyan.WithAlpha(205);
        beam.StrokeWidth = 1.3f;
        canvas.DrawLine(x, plot.Top, x, plot.Bottom, beam);

        return SKShader.CreateLinearGradient(new(x - plot.Width, 0), new(x, 0),
            [NavigationBlue.WithAlpha(100), NavigationBlue, new SKColor(0xE0, 0xFA, 0xFF)],
            [0, .88f, 1], SKShaderTileMode.Repeat);
    }

    private void DrawDashboardPlot(SKCanvas canvas, SKPaint text, RenderMotion ship, RenderMotion? target,
        SKBitmap? targetImage, long uiTimeMs)
    {
        var plot = SKRect.Create(408, 8, 218, 72);
        TabletopStyle.Field(canvas, plot);
        using var restore = new SKAutoCanvasRestore(canvas, true);
        plot.Inflate(-2, -2);
        canvas.ClipRect(plot);
        using var ink = new SKPaint { Color = TabletopStyle.Secondary.WithAlpha(40), StrokeWidth = 1 };
        for (int i = 0; i < 10; i++) canvas.DrawLine(418 + i * 22, 11, 418 + i * 22, 77, ink);
        for (int i = 0; i < 3; i++) canvas.DrawLine(412, 22 + i * 22, 622, 22 + i * 22, ink);

        var points = _dashboardLine?.Points ?? _dashboardDrift;
        double left = ship.X, right = left, top = ship.Y, bottom = top;
        void Include(double x, double y)
        {
            left = Math.Min(x, left);
            right = Math.Max(x, right);
            top = Math.Min(y, top);
            bottom = Math.Max(y, bottom);
        }
        foreach (var p in points) Include(p.X, p.Y);
        if (target is { } t) Include(t.X, t.Y);
        // Only draw a lead guide when this exact contact has a predicted encounter.
        FutureTrajectoryPoint? meeting = null;
        if (target != null && DashboardContactId == target.Value.ObjectId && NavigationEtaMs != null && points.Count > 1 &&
            (_dashboardLine!.Final.Request.Mode == FlightModes.Intercept || ActiveNavigation == "ApproachTo"))
        {
            var final = _dashboardLine.Final;
            meeting = final.MeetingX is double x && final.MeetingY is double y ? new(x, y) : points[^1];
            Include(meeting.Value.X, meeting.Value.Y);
        }
        double scale = Math.Min((plot.Width - 30) / Math.Max(.001, right - left), (plot.Height - 22) / Math.Max(.001, bottom - top));
        SKPoint Project(double x, double y) => new(plot.MidX + (float)((x - left - (right - left) / 2) * scale),
            plot.MidY + (float)((y - top - (bottom - top) / 2) * scale));

        ink.IsAntialias = true;
        ink.Style = SKPaintStyle.Stroke;
        ink.StrokeWidth = 1.8f;
        ink.Color = NavigationBlue;
        var origin = Project(ship.X, ship.Y);
        using var path = new SKPath();
        path.MoveTo(origin);
        foreach (var p in points) path.LineTo(Project(p.X, p.Y));
        using var sweep = meeting.HasValue ? DrawPlotSweep(canvas, plot, uiTimeMs) : null;
        ink.Shader = sweep;
        canvas.DrawPath(path, ink);
        ink.Shader = null;

        ink.Color = NavigationGold;
        ink.StrokeWidth = 1.4f;
        void Reticle(SKPoint p)
        {
            canvas.DrawCircle(p, 7, ink);
            for (int i = -1; i <= 1; i += 2)
            {
                canvas.DrawLine(p.X + 5 * i, p.Y, p.X + 10 * i, p.Y, ink);
                canvas.DrawLine(p.X, p.Y + 5 * i, p.X, p.Y + 10 * i, ink);
            }
        }
        if (target is { } contact)
        {
            var p = Project(contact.X, contact.Y);
            if (meeting is { } hit)
            {
                var end = Project(hit.X, hit.Y);
                using var dash = SKPathEffect.CreateDash([5, 4], 0);
                ink.PathEffect = dash;
                canvas.DrawLine(p, end, ink);
                ink.PathEffect = null;
                Reticle(end);
            }
            if (targetImage != null)
            {
                float scaleImage = 16f / Math.Max(targetImage.Width, targetImage.Height);
                float w = targetImage.Width * scaleImage, h = targetImage.Height * scaleImage;
                canvas.DrawBitmap(targetImage, SKRect.Create(p.X - w / 2, p.Y - h / 2, w, h));
            }
            Reticle(p);
            bool after = p.X < plot.MidX;
            DashboardText(canvas, text, contact.ObjectId, p.X + (after ? 13 : -13),
                Math.Clamp(p.Y - 8, 19, 68), 11, 90, NavigationGold, after ? SKTextAlign.Left : SKTextAlign.Right);
        }
        canvas.Translate(origin.X, origin.Y);
        // The tactical carrier atlas contains 32 clockwise headings in eight columns.
        if (DashboardArt.Ship is { } atlas)
        {
            const int columns = 8, frames = 32;
            int frame = ((int)Math.Round(CourseOf(ship) * frames / 360) % frames + frames) % frames;
            float size = atlas.Width / (float)columns;
            var source = SKRect.Create(frame % columns * size, frame / columns * size, size, size);
            // The hull occupies roughly half of the transparent frame.
            canvas.DrawBitmap(atlas, source, SKRect.Create(-20, -20, 40, 40));
            return;
        }
        canvas.RotateDegrees((float)CourseOf(ship));
        path.Reset();
        path.MoveTo(0, -10);
        path.LineTo(6, 7);
        path.LineTo(0, 4);
        path.LineTo(-6, 7);
        path.Close();
        ink.Style = SKPaintStyle.Fill;
        ink.Color = NavigationBlue;
        canvas.DrawPath(path, ink);
        ink.Style = SKPaintStyle.Stroke;
        ink.Color = TabletopStyle.Edge;
        canvas.DrawPath(path, ink);
    }
}
