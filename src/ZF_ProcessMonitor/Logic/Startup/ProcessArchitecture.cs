using System.Diagnostics;

namespace ZF_ProcessMonitor.Logic.Startup;

internal static class ProcessArchitecture
{
    public static string Read(int pid)
    {
        try
        {
            if (OperatingSystem.IsLinux())
            {
                using var stream = File.OpenRead($"/proc/{pid}/exe");
                Span<byte> header = stackalloc byte[5];
                stream.ReadExactly(header);
                if (header[0] == 0x7f && header[1] == 'E' && header[2] == 'L' && header[3] == 'F')
                    return header[4] switch { 1 => "x32", 2 => "x64", _ => "N/A" };
            }
            if (OperatingSystem.IsMacOS())
            {
                using var process = Process.GetProcessById(pid);
                var path = process.MainModule?.FileName;
                if (path is null) return "N/A";
                using var stream = File.OpenRead(path);
                Span<byte> header = stackalloc byte[4];
                stream.ReadExactly(header);
                return System.Buffers.Binary.BinaryPrimitives.ReadUInt32BigEndian(header) switch
                {
                    0xfeedface or 0xcefaedfe => "x32",
                    0xfeedfacf or 0xcffaedfe => "x64",
                    _ => "N/A"
                };
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidOperationException or System.ComponentModel.Win32Exception or NotSupportedException) { }
        return "N/A";
    }
}
