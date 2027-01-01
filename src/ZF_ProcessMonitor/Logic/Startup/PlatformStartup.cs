using ZF_ProcessMonitor.Models;

namespace ZF_ProcessMonitor.Logic.Startup;

internal static class PlatformStartup
{
    public static StartupEntry[] Find()
    {
        if (OperatingSystem.IsWindows()) return [.. RegistrySearch.Find(), .. AppSearch.Find()];
        var entries = new List<StartupEntry>();
        var home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        if (OperatingSystem.IsLinux())
        {
            var config = Environment.GetEnvironmentVariable("XDG_CONFIG_HOME");
            Scan(Path.Combine(string.IsNullOrEmpty(config) ? Path.Combine(home, ".config") : config, "autostart"), "*.desktop", entries);
            foreach (var dir in (Environment.GetEnvironmentVariable("XDG_CONFIG_DIRS") ?? "/etc/xdg").Split(':', StringSplitOptions.RemoveEmptyEntries))
                Scan(Path.Combine(dir, "autostart"), "*.desktop", entries);
        }
        else if (OperatingSystem.IsMacOS())
        {
            Scan(Path.Combine(home, "Library/LaunchAgents"), "*.plist", entries);
            foreach (var dir in new[] { "/Library/LaunchAgents", "/Library/LaunchDaemons", "/System/Library/LaunchAgents", "/System/Library/LaunchDaemons" })
                Scan(dir, "*.plist", entries);
        }
        return entries.ToArray();
    }

    private static void Scan(string directory, string pattern, List<StartupEntry> entries)
    {
        try
        {
            foreach (var path in Directory.EnumerateFiles(directory, pattern))
                entries.Add(new StartupEntry(directory, Path.GetFileNameWithoutExtension(path), path));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
    }
}
