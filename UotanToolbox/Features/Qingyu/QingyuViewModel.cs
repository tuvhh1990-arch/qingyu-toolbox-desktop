using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Material.Icons;
using UotanToolbox.Common;
using UotanToolbox.Common.Devices;

namespace UotanToolbox.Features.Qingyu;

/// <summary>
/// 晴雨专属页：主视觉 + 设备概览 + 快捷操作 + 内置命令终端。
/// </summary>
public partial class QingyuViewModel : MainPageBase
{
    private const string Adb = "adb";
    private const string Fastboot = "fastboot";

    [ObservableProperty] private string _deviceName = "--";
    [ObservableProperty] private string _deviceStatus = "--";
    [ObservableProperty] private string _batteryText = "--";
    [ObservableProperty] private string _memoryText = "--";
    [ObservableProperty] private string _memoryPercent = "--";
    [ObservableProperty] private string _storageText = "--";
    [ObservableProperty] private string _storagePercent = "--";
    [ObservableProperty] private string _batteryPercent = "--";
    [ObservableProperty] private string _memoryDetail = "--";
    [ObservableProperty] private string _storageDetail = "--";
    [ObservableProperty] private double _batteryValue;
    [ObservableProperty] private double _memoryValue;
    [ObservableProperty] private double _storageValue;
    [ObservableProperty] private string _commandInput = string.Empty;
    [ObservableProperty] private string _logText = "晴雨终端就绪。输入 shell 命令直接执行，也可以 adb / fastboot 开头调用原生命令。\n";
    [ObservableProperty] private bool _isBusy;

    /// <summary>主视觉上的版本号，跟着程序版本走，避免每次发版还要改 XAML。</summary>
    public string VersionText => "v" + Global.currentVersion;

    [ObservableProperty] private bool _isConnected;

    public QingyuViewModel() : base("晴雨", MaterialIconKind.UmbrellaOutline, -2000)
    {
        _ = RefreshLoop();
    }

    private static bool HasDevice => !string.IsNullOrWhiteSpace(Global.thisdevice);

    /// <summary>安装目录里是否带着可用的 adb / fastboot 可执行文件。</summary>
    private static bool ToolsReady =>
        File.Exists(Global.AdbPath) && File.Exists(Global.FastbootPath);

    private static bool IsAndroid => HasDevice && Global.DeviceManager?.Devices
        .Any(d => d.Id == Global.thisdevice && d.Transport == TransportType.Adb) == true;

    private static bool IsFastboot => HasDevice && Global.DeviceManager?.Devices
        .Any(d => d.Id == Global.thisdevice && d.Transport == TransportType.Fastboot) == true;

    private void AppendLog(string text)
    {
        Dispatcher.UIThread.Post(() =>
        {
            LogText += text.EndsWith('\n') ? text : text + Environment.NewLine;
            if (LogText.Length > 60000)
            {
                LogText = LogText[^40000..];
            }
        });
    }

    private async Task RefreshLoop()
    {
        while (true)
        {
            try
            {
                if (Global.checkdevice && HasDevice && IsAndroid)
                {
                    await RefreshDeviceInfo();
                }
                else if (HasDevice && IsFastboot)
                {
                    await Dispatcher.UIThread.InvokeAsync(() =>
                    {
                        DeviceName = string.IsNullOrWhiteSpace(Global.thisdevice) ? "设备" : Global.thisdevice;
                        DeviceStatus = "已连接 · Fastboot";
                        IsConnected = true;
                        BatteryText = MemoryText = StorageText = "--";
                        BatteryPercent = MemoryPercent = StoragePercent = "--";
                        MemoryDetail = StorageDetail = "--";
                        BatteryValue = MemoryValue = StorageValue = 0;
                    });
                }
                else if (!HasDevice)
                {
                    await Dispatcher.UIThread.InvokeAsync(() =>
                    {
                        DeviceName = ToolsReady ? "--" : "工具缺失";
                        DeviceStatus = ToolsReady
                            ? "未连接设备"
                            : "缺少 Bin 组件（platform-tools）";
                        IsConnected = false;
                        BatteryText = MemoryText = StorageText = "--";
                        BatteryPercent = MemoryPercent = StoragePercent = "--";
                        MemoryDetail = StorageDetail = "--";
                        BatteryValue = MemoryValue = StorageValue = 0;
                    });
                }
            }
            catch
            {
                // 设备掉线时静默，下一轮继续
            }

            await Task.Delay(TimeSpan.FromSeconds(10));
        }
    }

    [RelayCommand]
    private async Task Refresh() => await RefreshDeviceInfo();

    private async Task RefreshDeviceInfo()
    {
        if (!HasDevice)
        {
            return;
        }

        string model = (await FeaturesHelper.AdbCmd(Global.thisdevice, "shell getprop ro.product.model")).Trim();
        string batteryRaw = await FeaturesHelper.AdbCmd(Global.thisdevice, "shell dumpsys battery");
        int level = ParseInt(batteryRaw, "level:", 0);

        string memRaw = await FeaturesHelper.AdbCmd(Global.thisdevice, "shell cat /proc/meminfo");
        long memTotal = ParseLong(memRaw, "MemTotal:", 0);
        long memAvail = ParseLong(memRaw, "MemAvailable:", ParseLong(memRaw, "MemFree:", 0));
        double memPercent = memTotal > 0 ? (memTotal - memAvail) * 100.0 / memTotal : 0;

        string dfRaw = await FeaturesHelper.AdbCmd(Global.thisdevice, "shell df -k /data");
        (long usedKb, long totalKb) = ParseDf(dfRaw);
        double diskPercent = totalKb > 0 ? usedKb * 100.0 / totalKb : 0;

        await Dispatcher.UIThread.InvokeAsync(() =>
        {
            DeviceName = string.IsNullOrWhiteSpace(model) ? Global.thisdevice : model;
            DeviceStatus = "已连接 · ADB";
            IsConnected = true;
            BatteryText = $"{level}%";
            BatteryPercent = $"{level}%";
            BatteryValue = level;
            MemoryText = memTotal > 0 ? $"{memPercent:F0}%（{ToGb(memTotal - memAvail)} / {ToGb(memTotal)} GB）" : "--";
            MemoryPercent = memTotal > 0 ? $"{memPercent:F0}%" : "--";
            MemoryDetail = memTotal > 0 ? $"{ToGb(memTotal - memAvail)} / {ToGb(memTotal)} GB" : "--";
            MemoryValue = memPercent;
            StorageText = totalKb > 0 ? $"{diskPercent:F0}%（{ToGb(usedKb * 1024)} / {ToGb(totalKb * 1024)} GB）" : "--";
            StoragePercent = totalKb > 0 ? $"{diskPercent:F0}%" : "--";
            StorageDetail = totalKb > 0 ? $"{ToGb(usedKb * 1024)} / {ToGb(totalKb * 1024)} GB" : "--";
            StorageValue = diskPercent;
        });
    }

    private static double ToGb(long bytes) => Math.Round(bytes / 1024.0 / 1024.0 / 1024.0, 1);

    private static int ParseInt(string text, string key, int fallback)
    {
        string? line = text.Split('\n').FirstOrDefault(l => l.Contains(key));
        if (line is null)
        {
            return fallback;
        }

        string value = line[(line.IndexOf(key, StringComparison.Ordinal) + key.Length)..].Trim();
        return int.TryParse(value, out int result) ? result : fallback;
    }

    private static long ParseLong(string text, string key, long fallback)
    {
        string? line = text.Split('\n').FirstOrDefault(l => l.Contains(key));
        if (line is null)
        {
            return fallback;
        }

        string value = line[(line.IndexOf(key, StringComparison.Ordinal) + key.Length)..].Trim().Split(' ')[0];
        return long.TryParse(value, out long result) ? result * 1024 : fallback;
    }

    private static (long used, long total) ParseDf(string text)
    {
        // 部分机型的 df 输出会折行，所以从匹配 /data 的那一行往前拼到出现表头为止，
        // 再从合并后的字段里取前两个纯数字（容量、已用），避免列错位算出离谱的百分比。
        string[] lines = text.Split('\n');
        StringBuilder merged = new();
        for (int i = 0; i < lines.Length; i++)
        {
            if (!lines[i].Contains("/data", StringComparison.Ordinal))
            {
                continue;
            }

            int start = i;
            while (start > 0 && lines[start - 1].Trim().Length > 0 && !lines[start - 1].Contains("Filesystem", StringComparison.OrdinalIgnoreCase))
            {
                start--;
            }

            for (int j = start; j <= i; j++)
            {
                merged.Append(lines[j]).Append(' ');
            }
            break;
        }

        if (merged.Length == 0)
        {
            return (0, 0);
        }

        List<long> numbers = merged.ToString()
            .Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Where(t => long.TryParse(t, out _))
            .Select(long.Parse)
            .ToList();

        return numbers.Count >= 2 ? (numbers[1], numbers[0]) : (0, 0);
    }

    [RelayCommand]
    private async Task RunCommand()
    {
        string input = CommandInput.Trim();
        if (input.Length == 0 || IsBusy)
        {
            return;
        }

        IsBusy = true;
        AppendLog($"> {input}");
        try
        {
            string output;
            if (input.StartsWith("adb ", StringComparison.OrdinalIgnoreCase))
            {
                output = await CallExternalProgram.ADB(WithDevice(input[4..]));
            }
            else if (input.StartsWith("fastboot ", StringComparison.OrdinalIgnoreCase))
            {
                output = await CallExternalProgram.Fastboot(WithDevice(input[9..]));
            }
            else if (IsFastboot)
            {
                output = await FeaturesHelper.FastbootCmd(Global.thisdevice, input);
            }
            else if (HasDevice)
            {
                output = await FeaturesHelper.AdbCmd(Global.thisdevice, "shell " + input);
            }
            else
            {
                output = ToolsReady
                    ? "未连接设备。可先执行 adb devices 或 fastboot devices 检查。"
                    : "缺少 adb / fastboot 组件（Bin/platform-tools），请用完整安装包重新安装。";
            }

            AppendLog(string.IsNullOrWhiteSpace(output) ? "（无输出）" : output.TrimEnd());
        }
        catch (Exception ex)
        {
            AppendLog($"执行失败：{ex.Message}");
        }
        finally
        {
            IsBusy = false;
            CommandInput = string.Empty;
        }
    }

    /// <summary>
    /// 用户直接输入 adb / fastboot 原生命令时，若已选中设备且命令里没写 -s，就补上当前设备，
    /// 否则接了两台手机会直接报 "more than one device"。
    /// </summary>
    private static string WithDevice(string args)
    {
        string trimmed = args.TrimStart();
        if (string.IsNullOrWhiteSpace(trimmed) || trimmed.StartsWith("-s ", StringComparison.Ordinal))
        {
            return args;
        }

        if ((trimmed.StartsWith("devices", StringComparison.OrdinalIgnoreCase)
             || trimmed.StartsWith("start-server", StringComparison.OrdinalIgnoreCase)
             || trimmed.StartsWith("kill-server", StringComparison.OrdinalIgnoreCase))
            && !HasDevice)
        {
            return args;
        }

        return HasDevice ? $"-s {Global.thisdevice} {trimmed}" : args;
    }

    [RelayCommand]
    private void ClearLog()
    {
        LogText = string.Empty;
    }

    [RelayCommand]
    private async Task Reboot(string target)
    {
        if (!HasDevice)
        {
            AppendLog("未连接设备，无法执行重启。");
            return;
        }

        // fastboot 模式下 adb reboot 无效，必须走 fastboot 自己的重启指令
        bool fastbootMode = IsFastboot;
        string command = target switch
        {
            "system" => fastbootMode ? "reboot" : "reboot",
            "recovery" => fastbootMode ? "reboot-recovery" : "reboot recovery",
            "fastboot" => fastbootMode ? "reboot-bootloader" : "reboot bootloader",
            "edl" => fastbootMode ? "oem edl" : "reboot edl",
            _ => "reboot"
        };

        AppendLog($"> {(fastbootMode ? "fastboot " : "adb ")}{command}");
        try
        {
            string output = fastbootMode
                ? await FeaturesHelper.FastbootCmd(Global.thisdevice, command)
                : await FeaturesHelper.AdbCmd(Global.thisdevice, command);
            AppendLog(string.IsNullOrWhiteSpace(output) ? "已发送重启指令。" : output.TrimEnd());
        }
        catch (Exception ex)
        {
            AppendLog($"执行失败：{ex.Message}");
        }
    }

    [RelayCommand]
    private async Task Screenshot()
    {
        if (!HasDevice)
        {
            AppendLog("未连接设备，无法截屏。");
            return;
        }

        if (IsBusy)
        {
            return;
        }

        IsBusy = true;
        AppendLog("> 截图到电脑");
        string remote = "/sdcard/qingyu_screenshot.png";
        try
        {
            await FeaturesHelper.AdbCmd(Global.thisdevice, $"shell screencap -p {remote}");
            string local = Path.Combine(ResolveSaveDirectory(), $"qingyu-{DateTime.Now:yyyyMMdd-HHmmss}.png");
            string result = await CallExternalProgram.ADB($"-s {Global.thisdevice} pull {remote} \"{local}\"");
            await FeaturesHelper.AdbCmd(Global.thisdevice, $"shell rm {remote}");
            if (File.Exists(local))
            {
                AppendLog($"截屏已保存：{local}");
            }
            else
            {
                string detail = string.IsNullOrWhiteSpace(result) ? "未能从设备取回截图文件" : result.Trim();
                AppendLog($"截屏失败：{detail}");
            }
        }
        catch (Exception ex)
        {
            AppendLog($"截屏失败：{ex.Message}");
        }
        finally
        {
            IsBusy = false;
        }
    }

    /// <summary>
    /// Linux / macOS 上不一定有“桌面”目录，GetFolderPath 会返回空串，
    /// 这时 Path.Combine 会得到相对路径、图片被写进程序目录。这里按桌面 → 文档 → 用户目录 → 临时目录依次兜底。
    /// </summary>
    private static string ResolveSaveDirectory()
    {
        string[] candidates =
        [
            Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory),
            Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
            Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
            Path.GetTempPath()
        ];

        foreach (string candidate in candidates)
        {
            if (string.IsNullOrWhiteSpace(candidate))
            {
                continue;
            }

            try
            {
                Directory.CreateDirectory(candidate);
                return candidate;
            }
            catch
            {
                // 换下一个候选目录
            }
        }

        return Path.GetTempPath();
    }
}