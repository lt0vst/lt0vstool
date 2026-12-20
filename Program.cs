using System;
using System.Reflection;

namespace lt0vstool;

public static class Program
{
    [STAThread]
    private static void Main(string[] args)
    {
        Environment.SetEnvironmentVariable("MICROSOFT_WINDOWSAPPRUNTIME_BASE_DIRECTORY", AppContext.BaseDirectory);
        var type = Assembly.GetExecutingAssembly().GetType("lt0vstool.XamlGeneratedProgram");
        type?.GetMethod("XamlGeneratedMain", BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public)?.Invoke(null, null);
    }
}