using DeepSpaceSaga.Client.UI;

namespace DeepSpaceSaga.Client.Tests;

public class Alpha6025
{
    [Fact]
    public void LogUnavailable()
    {
        var folder = Directory.CreateTempSubdirectory();
        try
        {
            var file = Path.Combine(folder.FullName, "Interface.log");
            using (File.Open(file, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                InterfaceLog.Append(file, "discard");
            Assert.Empty(File.ReadAllText(file));
            InterfaceLog.Append(folder.FullName, "invalid target");
            InterfaceLog.Append(file, "resumed");
            Assert.Equal("resumed", File.ReadAllText(file).Trim());
        }
        finally { folder.Delete(true); }
    }
}
