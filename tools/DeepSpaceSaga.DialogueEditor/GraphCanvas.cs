namespace DialogueEditor;

public static class GraphCanvas
{
    private static string Read(string name)
    {
        using var reader = new StreamReader(typeof(GraphCanvas).Assembly.GetManifestResourceStream("DialogueEditor." + name + ".html")!);
        return reader.ReadToEnd();
    }

    public static string Page() => Read("GraphView").Replace("// Extensions", Read("Inspector")).Replace("// Preview", Read("Preview"));
}
