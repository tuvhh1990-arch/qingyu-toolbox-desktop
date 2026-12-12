using Avalonia;
using ShowMeTheXaml;
using System;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using UotanToolbox.Common;

namespace UotanToolbox;

internal static class Program
{
    // Initialization code. Don't use any Avalonia, third-party APIs or any
    // SynchronizationContext-reliant code before AppMain is called: things aren't initialized
    // yet and stuff might break.
    [STAThread]
    public static void Main(string[] args)
    {
        // 兜底记录未捕获异常，避免程序直接消失且没有任何线索
        AppDomain.CurrentDomain.UnhandledException += (_, e) =>
            WriteCrashLog("AppDomain", e.ExceptionObject as Exception);
        TaskScheduler.UnobservedTaskException += (_, e) =>
        {
            WriteCrashLog("Task", e.Exception);
            e.SetObserved();
        };

        try
        {
            _ = BuildAvaloniaApp()
            .StartWithClassicDesktopLifetime(args);
        }
        catch (Exception ex)
        {
            WriteCrashLog("Startup", ex);
            throw;
        }
    }

    private static void WriteCrashLog(string stage, Exception? ex)
    {
        try
        {
            string dir = string.IsNullOrEmpty(Global.log_path) ? AppContext.BaseDirectory : Global.log_path;
            _ = Directory.CreateDirectory(dir);
            string file = Path.Combine(dir, "error.log");
            File.AppendAllText(file,
                $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] [{stage}] {ex?.GetType().FullName}: {ex?.Message}{Environment.NewLine}{ex?.StackTrace}{Environment.NewLine}{Environment.NewLine}");
        }
        catch
        {
            // 记录日志本身失败时不再抛出新异常
        }
    }

    // Avalonia configuration, don't remove; also used by visual designer.
    public static AppBuilder BuildAvaloniaApp()
    {
        Global.runpath = System.AppDomain.CurrentDomain.BaseDirectory;//获取工具运行路径
        Global.tmp_path = Path.GetTempPath();
        if (OperatingSystem.IsLinux())
        {
            if (RuntimeInformation.OSArchitecture == Architecture.X64)
            {
                Global.System = "Linux_AMD64";
            }
            else if (RuntimeInformation.OSArchitecture == Architecture.Arm64)
            {
                Global.System = "Linux_AArch64";
            }
            else if (RuntimeInformation.OSArchitecture == Architecture.LoongArch64)
            {
                Global.System = "Linux_LoongArch64";
            }
            Global.log_path = Global.tmp_path;
        }
        else if (OperatingSystem.IsMacOS())
        {
            Global.System = "macOS";
            Global.log_path = Path.Combine(Global.runpath, "Log");
            _ = Directory.CreateDirectory(Global.log_path);
            Global.backup_path = Path.Combine(Global.runpath, "Backup");
            _ = Directory.CreateDirectory(Global.backup_path);
        }
        else if (OperatingSystem.IsWindows())
        {
            Global.log_path = Path.Combine(Global.runpath, "Log");
            _ = Directory.CreateDirectory(Global.log_path);
            Global.backup_path = Path.Combine(Global.runpath, "Backup");
            _ = Directory.CreateDirectory(Global.backup_path);
        }
        Global.bin_path = Path.Combine(Global.runpath, "Bin");
        Global.serviceID = "uotan-" + StringHelper.RandomString(8);
        Global.password = StringHelper.RandomString(8);
        // Magisk 修补所需资源：目录里没有就保持为空，由界面给出明确提示，不再静默失败
        string magiskCsv = Path.Combine(Global.bin_path, "MagiskPatcher.csv");
        if (File.Exists(magiskCsv))
        {
            Global.BootPatchPath = magiskCsv;
        }
        else if (File.Exists(Path.Combine(Global.bin_path, "MagiskPatcher", "MagiskPatcher.csv")))
        {
            Global.BootPatchPath = Path.Combine(Global.bin_path, "MagiskPatcher", "MagiskPatcher.csv");
        }
        string apkDir = Path.Combine(Global.runpath, "APK");
        if (Directory.Exists(apkDir))
        {
            // 兼容代理下载改名 / 版本升级，优先取文件名里带 Magisk 的 apk
            string[] apkFiles = Directory.GetFiles(apkDir, "*.apk");
            string? magiskApk = apkFiles.FirstOrDefault(p => Path.GetFileName(p).Contains("Magisk", StringComparison.OrdinalIgnoreCase))
                                ?? apkFiles.FirstOrDefault();
            if (magiskApk != null)
            {
                Global.MagiskAPKPath = magiskApk;
            }
        }
        // Override with persisted user settings if available
        if (!string.IsNullOrEmpty(UotanToolbox.Settings.Default.BootPatchPath)
            && File.Exists(UotanToolbox.Settings.Default.BootPatchPath))
        {
            Global.BootPatchPath = UotanToolbox.Settings.Default.BootPatchPath;
        }
        if (!string.IsNullOrEmpty(UotanToolbox.Settings.Default.BackupPath)
            && Directory.Exists(UotanToolbox.Settings.Default.BackupPath))
        {
            Global.backup_path = UotanToolbox.Settings.Default.BackupPath;
        }
        // No need to set default for Windows
        return AppBuilder.Configure<App>()
                         .UsePlatformDetect()
                         .WithInterFont()
                         .LogToTrace()
                         .UseXamlDisplay();
    }
}