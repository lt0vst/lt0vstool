using System;
using System.ComponentModel;
using System.Diagnostics;

namespace lt0vstool;

public static class HiddenPanels
{
    public static (bool Ok, string? Error) Open(string target, string arguments = "", bool elevated = false)
    {
        try
        {
            var info = new ProcessStartInfo
            {
                FileName = target,
                Arguments = arguments,
                UseShellExecute = true
            };
            if (elevated)
            {
                info.Verb = "runas";
            }

            Process.Start(info);
            return (true, null);
        }
        catch (Win32Exception ex) when (ex.NativeErrorCode == 1223)
        {
            return (false, null);
        }
        catch (Exception ex)
        {
            return (false, ex.Message);
        }
    }
}