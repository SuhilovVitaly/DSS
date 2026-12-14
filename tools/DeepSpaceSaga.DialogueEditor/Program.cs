using DialogueEditor;

if (args.Length == 0) throw new ArgumentException("Укажите папку сценария с файлом ScenarioContent.json.");
var packages = args.Select(path => new ScenarioWorkspace(path)).ToArray();
var app = WebApplication.CreateBuilder().Build();
app.Urls.Clear();
app.Urls.Add("http://127.0.0.1:5183");
app.Use(async (ctx, next) =>
{
    if (ctx.Request.Host.Value != "127.0.0.1:5183" ||
        ctx.Request.Method != "GET" && ctx.Request.Headers.Origin != "http://127.0.0.1:5183")
    {
        ctx.Response.StatusCode = 403;
        return;
    }
    ctx.Response.Headers.CacheControl = "no-store";
    try { await next(); }
    catch (Exception ex) when (!ctx.Response.HasStarted)
    {
        ctx.Response.StatusCode = 400;
        await ctx.Response.WriteAsync(ex.Message);
    }
});
app.MapGet("/packages", () => packages.Select(p => Path.GetFileName(p.Root)));
app.MapGet("/api/{id:int}", (int id) => packages[id]);
app.MapPost("/api/{id:int}/create", (int id, string title) => packages[id].Create(title));
app.MapGet("/", () => Results.Content("""
    <!doctype html><html lang="ru"><meta charset="utf-8"><title>Редактор диалогов</title>
    <select id="packs"></select><h2>Сцены</h2><ol></ol><button>＋ Новая сцена</button><h3>Служебные</h3><aside></aside>
    <script type="module">
    const packs=document.querySelector('select'), list=document.querySelector('ol')
    for (const name of await (await fetch('/packages')).json()) packs.add(new Option(name))
    async function load(){
      const p=await (await fetch('/api/'+packs.selectedIndex)).json()
      list.replaceChildren(...p.scenes.map(s=>Object.assign(document.createElement('li'),{textContent:s.displayName})))
      document.querySelector('aside').textContent=p.services.join(', ')
    }
    packs.onchange=load
    document.querySelector('button').onclick=async()=>{
      const title=prompt('Название сцены')
      if(title){await fetch('/api/'+packs.selectedIndex+'/create?title='+encodeURIComponent(title),{method:'POST'});load()}
    }
    load()
    </script></html>
    """, "text/html"));
app.Run();
