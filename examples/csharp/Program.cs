using System;
using System.IO;
using System.Runtime.InteropServices;

// RenderCode v1.0.0 — .NET 8 P/Invoke Integration Example
// Download native library from: https://renderlabels.com/rendercode/rendercode-sdk-1.0.0.zip
class Program
{
    [DllImport("rendercode", CallingConvention = CallingConvention.Cdecl)]
    private static extern IntPtr rc_encode_svg([MarshalAs(UnmanagedType.LPUTF8Str)] string input);

    static void Main()
    {
        string samplePath = Path.Combine("samples", "inputs", "gs1_datamatrix.json");
        Console.WriteLine("RenderCode v1.0.0 (.NET 8 Demo)");
        Console.WriteLine($"Synthetic fixture: {samplePath} (exists={File.Exists(samplePath)})");
        Console.WriteLine("Docs: https://renderlabels.com/rendercode/manual.html");
    }
}
