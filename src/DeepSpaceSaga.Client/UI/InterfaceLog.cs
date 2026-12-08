using System.Globalization;

namespace DeepSpaceSaga.Client.UI;

/// <summary>
/// Thread-safe helper that appends timestamped UI events to Interface.log
/// in the application working directory, or the configured validation root. Every call flushes to disk.
/// </summary>
public static class InterfaceLog
{
    public static string FileName
    {
        get
        {
            string? root = Environment.GetEnvironmentVariable("DSS_VALIDATION_ROOT");
            if (string.IsNullOrWhiteSpace(root)) return PublicDemoProfile.Enabled ? Path.Combine(PublicDemoProfile.Root, "Interface.log") : "Interface.log";
            if (!Path.IsPathFullyQualified(root)) throw new InvalidOperationException("DSS_VALIDATION_ROOT must be absolute.");
            return Path.Combine(root, "Interface.log");
        }
    }

    private static readonly object Sync = new();

    /// <summary>
    /// Append a single line: "[yyyy-MM-dd HH:mm:ss] {message}".
    /// </summary>
    public static void Write(string message)
    {
        string line = $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture)}] {message}";
        lock (Sync)
        {
            using var stream = new FileStream(
                FileName, FileMode.Append, FileAccess.Write, FileShare.ReadWrite);
            using var writer = new StreamWriter(stream);
            writer.WriteLine(line);
            writer.Flush();
        }
    }
}
