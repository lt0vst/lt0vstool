using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Management;
using System.Text;
using Microsoft.Win32;

namespace lt0vstool;

public static class SystemReport
{
    public static string Build()
    {
        var sb = new StringBuilder();
        Section(sb, "操作系统");
        BuildOs(sb);
        Section(sb, "处理器");
        BuildCpu(sb);
        Section(sb, "主板与固件");
        BuildBoard(sb);
        Section(sb, "内存");
        BuildMemory(sb);
        Section(sb, "显卡与显示器");
        BuildGpu(sb);
        Section(sb, "存储");
        BuildStorage(sb);
        Section(sb, "网络");
        BuildNetwork(sb);
        Section(sb, "声卡与输入设备");
        BuildDevices(sb);
        Section(sb, "运行环境");
        BuildRuntime(sb);
        return sb.ToString().TrimEnd();
    }

    private static void Section(StringBuilder sb, string title) => sb.AppendLine().AppendLine($"[{title}]");

    private static void Line(StringBuilder sb, string key, object? value)
    {
        var text = value?.ToString()?.Trim();
        if (string.IsNullOrWhiteSpace(text))
        {
            return;
        }

        sb.AppendLine($"{key}: {text}");
    }

    private static string? ProductName(int build, string? edition)
    {
        if (build <= 0)
        {
            return null;
        }

        var version = build >= 22000 ? "Windows 11" : "Windows 10";
        var suffix = edition switch
        {
            "Professional" or "ProfessionalN" => "Pro",
            "ProfessionalEducation" or "ProfessionalEducationN" => "Pro Education",
            "ProfessionalWorkstation" or "ProfessionalWorkstationN" => "Pro for Workstations",
            "Enterprise" or "EnterpriseN" => "Enterprise",
            "EnterpriseS" or "EnterpriseSN" or "EnterpriseLTSC" => "Enterprise LTSC",
            "Education" or "EducationN" => "Education",
            "Core" or "CoreN" or "CoreSingleLanguage" => "Home",
            "CoreCountrySpecific" => "Home China",
            "IoTEnterprise" or "IoTEnterpriseK" => "IoT Enterprise",
            "ServerStandard" => "Server Standard",
            "ServerDatacenter" => "Server Datacenter",
            _ => null
        };

        return suffix is null ? version : $"{version} {suffix}";
    }
    private static void Try(Action action)
    {
        try
        {
            action();
        }
        catch
        {
        }
    }

    private static List<ManagementObject> Query(string wql)
    {
        var result = new List<ManagementObject>();
        using var searcher = new ManagementObjectSearcher(wql);
        using var collection = searcher.Get();
        foreach (ManagementObject item in collection)
        {
            result.Add(item);
        }

        return result;
    }

    private static string Join(object? value) =>
        value is Array array ? string.Join(", ", array.Cast<object>()) : value?.ToString() ?? "";

    private static void BuildOs(StringBuilder sb) => Try(() =>
    {
        using var cv = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Microsoft\Windows NT\CurrentVersion");
        var build = Convert.ToInt32(cv?.GetValue("CurrentBuild") ?? 0);
        Line(sb, "版本", ProductName(build, cv?.GetValue("EditionID") as string));
        Line(sb, "功能更新", cv?.GetValue("DisplayVersion"));
        Line(sb, "内部版本", $"{cv?.GetValue("CurrentBuild")}.{cv?.GetValue("UBR")}");
        Line(sb, "安装类型", cv?.GetValue("InstallationType"));
        Line(sb, "系统目录", cv?.GetValue("SystemRoot"));
        Line(sb, "安装时间", FromUnix(cv?.GetValue("InstallDate")));
        Line(sb, "系统架构", Environment.Is64BitOperatingSystem ? "64-bit" : "32-bit");
        Line(sb, "计算机名", Environment.MachineName);
        Line(sb, "当前用户", $"{Environment.UserDomainName}\\{Environment.UserName}");
        Line(sb, "开机时长", TimeSpan.FromMilliseconds(Environment.TickCount64).ToString(@"d\天 hh\:mm\:ss"));
        using var tz = Registry.LocalMachine.OpenSubKey(@"SYSTEM\CurrentControlSet\Control\TimeZoneInformation");
        Line(sb, "时区", tz?.GetValue("TimeZoneKeyName"));
    });

    private static void BuildCpu(StringBuilder sb) => Try(() =>
    {
        foreach (var cpu in Query("SELECT * FROM Win32_Processor"))
        {
            Line(sb, "型号", cpu["Name"]);
            Line(sb, "厂商", cpu["Manufacturer"]);
            Line(sb, "插槽", cpu["SocketDesignation"]);
            Line(sb, "物理核心", cpu["NumberOfCores"]);
            Line(sb, "逻辑处理器", cpu["NumberOfLogicalProcessors"]);
            Line(sb, "基准频率", $"{cpu["MaxClockSpeed"]} MHz");
            Line(sb, "当前频率", $"{cpu["CurrentClockSpeed"]} MHz");
            Line(sb, "外频", $"{cpu["ExtClock"]} MHz");
            Line(sb, "二级缓存", $"{cpu["L2CacheSize"]} KB");
            Line(sb, "三级缓存", $"{cpu["L3CacheSize"]} KB");
            Line(sb, "电压", cpu["CurrentVoltage"]);
            Line(sb, "虚拟化", cpu["VirtualizationFirmwareEnabled"]);
            Line(sb, "指令集", cpu["Caption"]);
        }
    });

    private static void BuildBoard(StringBuilder sb) => Try(() =>
    {
        var system = Query("SELECT * FROM Win32_ComputerSystem").FirstOrDefault();
        if (system is not null)
        {
            Line(sb, "品牌", system["Manufacturer"]);
            Line(sb, "型号", system["Model"]);
            Line(sb, "系统类型", system["SystemType"]);
        }

        var board = Query("SELECT * FROM Win32_BaseBoard").FirstOrDefault();
        if (board is not null)
        {
            Line(sb, "主板厂商", board["Manufacturer"]);
            Line(sb, "主板型号", board["Product"]);
            Line(sb, "主板版本", board["Version"]);
            Line(sb, "主板序列号", board["SerialNumber"]);
        }

        var bios = Query("SELECT * FROM Win32_BIOS").FirstOrDefault();
        if (bios is not null)
        {
            Line(sb, "BIOS 厂商", bios["Manufacturer"]);
            Line(sb, "BIOS 版本", bios["SMBIOSBIOSVersion"]);
            Line(sb, "BIOS 日期", ConvertToDate(bios["ReleaseDate"]));
        }
    });

    private static void BuildMemory(StringBuilder sb) => Try(() =>
    {
        foreach (var os in Query("SELECT * FROM Win32_OperatingSystem").Take(1))
        {
            Line(sb, "物理内存", FormatBytes(ToBytes(os["TotalVisibleMemorySize"], 1024)));
            Line(sb, "可用内存", FormatBytes(ToBytes(os["FreePhysicalMemory"], 1024)));
            Line(sb, "虚拟内存总量", FormatBytes(ToBytes(os["TotalVirtualMemorySize"], 1024)));
            Line(sb, "虚拟内存可用", FormatBytes(ToBytes(os["FreeVirtualMemory"], 1024)));
        }

        var index = 1;
        foreach (var stick in Query("SELECT * FROM Win32_PhysicalMemory"))
        {
            sb.AppendLine($"  插槽 {index} [{stick["DeviceLocator"]}]: {FormatBytes(stick["Capacity"])}  " +
                $"{stick["Speed"]} MHz  {stick["Manufacturer"]}  {stick["PartNumber"]}");
            index++;
        }
    });

    private static void BuildGpu(StringBuilder sb) => Try(() =>
    {
        foreach (var gpu in Query("SELECT * FROM Win32_VideoController"))
        {
            sb.AppendLine($"  显卡: {gpu["Name"]}");
            sb.AppendLine($"    显存: {FormatBytes(gpu["AdapterRAM"])}");
            sb.AppendLine($"    驱动版本: {gpu["DriverVersion"]}  驱动日期: {ConvertToDate(gpu["DriverDate"])}");
            sb.AppendLine($"    当前分辨率: {gpu["CurrentHorizontalResolution"] ?? "-"} x {gpu["CurrentVerticalResolution"] ?? "-"}  " +
                $"刷新率 {gpu["CurrentRefreshRate"] ?? "-"} Hz  色彩 {gpu["CurrentBitsPerPixel"] ?? "-"} bit");
            sb.AppendLine($"    视频处理器: {gpu["VideoProcessor"]}");
        }

        foreach (var monitor in Query("SELECT * FROM Win32_DesktopMonitor"))
        {
            if (monitor["ScreenWidth"] is null or "")
            {
                continue;
            }
            sb.AppendLine($"  显示器: {monitor["Name"]}  {monitor["ScreenWidth"]} x {monitor["ScreenHeight"]}");
        }
    });

    private static void BuildStorage(StringBuilder sb) => Try(() =>
    {
        foreach (var disk in Query("SELECT * FROM Win32_DiskDrive"))
        {
            sb.AppendLine($"  物理磁盘: {disk["Model"]}");
            sb.AppendLine($"    容量: {FormatBytes(disk["Size"])}  接口: {disk["InterfaceType"]}  " +
                $"分区数: {disk["Partitions"]}  序列号: {disk["SerialNumber"]}");
        }

        foreach (var drive in Query("SELECT * FROM Win32_LogicalDisk WHERE DriveType=3"))
        {
            var size = Convert.ToDouble(drive["Size"]);
            var free = Convert.ToDouble(drive["FreeSpace"]);
            sb.AppendLine($"  分区 {drive["DeviceID"]}  文件系统 {drive["FileSystem"]}  " +
                $"已用 {FormatBytes(size - free)} / 总共 {FormatBytes(size)}  [{drive["VolumeName"]}]");
        }
    });

    private static void BuildNetwork(StringBuilder sb) => Try(() =>
    {
        foreach (var nic in Query("SELECT * FROM Win32_NetworkAdapterConfiguration WHERE IPEnabled=True"))
        {
            var ips = nic["IPAddress"] as string[] ?? Array.Empty<string>();
            var ipv4 = ips.FirstOrDefault(ip => ip.Contains('.'));
            var gateway = (nic["DefaultIPGateway"] as string[] ?? Array.Empty<string>())
                .FirstOrDefault(g => g.Contains('.'));
            sb.AppendLine($"  网卡: {nic["Description"]}");
            sb.AppendLine($"    IPv4: {ipv4 ?? "-"}  网关: {gateway ?? "-"}");
            sb.AppendLine($"    MAC: {nic["MACAddress"]}  DHCP: {nic["DHCPEnabled"]}  DNS: {Join(nic["DNSServerSearchOrder"])}");
        }

        foreach (var nic in Query("SELECT * FROM Win32_NetworkAdapter WHERE NetEnabled=True"))
        {
            sb.AppendLine($"  连接: {nic["Name"]}  {nic["Speed"]} bps  {nic["AdapterType"]}");
        }
    });

    private static void BuildDevices(StringBuilder sb) => Try(() =>
    {
        foreach (var card in Query("SELECT * FROM Win32_SoundDevice WHERE StatusInfo=3"))
        {
            sb.AppendLine($"  声卡: {card["Name"]}  驱动: {card["DriverVersion"]}");
        }

        var battery = Query("SELECT * FROM Win32_Battery").FirstOrDefault();
        if (battery is not null)
        {
            Line(sb, "电池名称", battery["Name"]);
            Line(sb, "电池状态", battery["Status"]);
            Line(sb, "剩余电量", $"{battery["EstimatedChargeRemaining"]}%");
        }
    });

    private static void BuildRuntime(StringBuilder sb) => Try(() =>
    {
        Line(sb, "运行库", System.Runtime.InteropServices.RuntimeInformation.FrameworkDescription);
        Line(sb, ".NET 版本", Environment.Version);
        Line(sb, "进程架构", System.Runtime.InteropServices.RuntimeInformation.ProcessArchitecture);
        Line(sb, "系统语言", CultureInfo.CurrentCulture.DisplayName);
        Line(sb, "系统目录", Environment.SystemDirectory);
    });

    private static string? FromUnix(object? raw)
    {
        if (raw is not int seconds || seconds <= 0)
        {
            return null;
        }
        return DateTimeOffset.FromUnixTimeSeconds(seconds).ToLocalTime().ToString("yyyy-MM-dd HH:mm");
    }

    private static string? ConvertToDate(object? raw)
    {
        if (raw is not string text || text.Length < 8)
        {
            return null;
        }
        try
        {
            return ManagementDateTimeConverter.ToDateTime(text).ToString("yyyy-MM-dd");
        }
        catch
        {
            return null;
        }
    }

    private static double? ToBytes(object? value, double factor)
    {
        if (value is null || !double.TryParse(value.ToString(), out var number) || number <= 0)
        {
            return null;
        }
        return number * factor;
    }

    private static string? FormatBytes(object? raw) => FormatBytes(ToBytes(raw, 1));

    private static string? FormatBytes(double? bytes)
    {
        if (bytes is not > 0)
        {
            return null;
        }

        var value = bytes.Value;
        var units = new[] { "B", "KB", "MB", "GB", "TB" };
        var index = 0;
        while (value >= 1024 && index < units.Length - 1)
        {
            value /= 1024;
            index++;
        }
        return $"{value:0.##} {units[index]}";
    }
}