using DialogueEditor;

if (args.Length == 0) throw new ArgumentException("Укажите папку сценария с файлом ScenarioContent.json.");
var packages = args.Select(path => new ScenarioWorkspace(path)).ToArray();
var app = WebApplication.CreateBuilder().Build();
app.Urls.Clear();
app.Urls.Add("http://127.0.0.1:5183");
using var gate = new SemaphoreSlim(1);
app.Use(async (ctx, next) =>
{
    if (ctx.Request.Host.Value != "127.0.0.1:5183" ||
        ctx.Request.Method != "GET" && ctx.Request.Headers.Origin != "http://127.0.0.1:5183")
    {
        ctx.Response.StatusCode = 403;
        return;
    }
    ctx.Response.Headers.CacheControl = "no-store";
    await gate.WaitAsync();
    try { await next(); }
    catch (Exception ex) when (!ctx.Response.HasStarted)
    {
        ctx.Response.StatusCode = 400;
        await ctx.Response.WriteAsync(ex.Message);
    }
    finally { gate.Release(); }
});
app.MapGet("/packages", () => packages.Select(p => Path.GetFileName(p.Root)));
app.MapGet("/api/{id:int}", (int id) => packages[id]);
app.MapPost("/api/{id:int}/create", (int id, string title) => packages[id].Create(title));
var graphs = packages.Select(p => new DialogueGraph(p)).ToArray();
app.MapPost("/api/{id:int}/graph", (int id, Edit command) => Results.Json(graphs[id].Apply(command)));
app.MapGet("/api/{id:int}/image/{key}", (int id, string key) => Results.Bytes(ScenePreview.Image(packages[id], key), "image/png"));
app.MapGet("/api/{id:int}/preview", (int id, int scene, string node, string language, string? actor) =>
    ScenePreview.At(packages[id], scene, node, language, actor));
app.MapPost("/api/{id:int}/save", (int id) =>
{
    PackageWriter.Save(packages[id]);
    return Results.Json(true);
});
app.MapGet("/", () => Results.Content(GraphCanvas.Page(), "text/html"));
app.Run();
