using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Platform;
using System;

namespace UotanToolbox.Features.DesktopPet;

/// <summary>
/// 桌面小宠物的开关与生命周期管理。
/// 状态记在 Settings.Default.DesktopPet，随程序启动自动恢复。
/// </summary>
public static class PetService
{
    private static PetWindow? _window;

    public static bool IsEnabled => _window is not null;

    /// <summary>启动时按上次选择恢复。</summary>
    public static void ApplySaved()
    {
        if (UotanToolbox.Settings.Default.DesktopPet)
        {
            Show();
        }
    }

    public static void SetEnabled(bool enabled)
    {
        if (enabled)
        {
            Show();
        }
        else
        {
            Hide();
        }

        UotanToolbox.Settings.Default.DesktopPet = enabled;
        try
        {
            UotanToolbox.Settings.Default.Save();
        }
        catch
        {
            // 保存失败不影响本次开关
        }
    }

    public static void Show()
    {
        if (_window is not null)
        {
            _window.Show();
            _window.Activate();
            return;
        }

        _window = new PetWindow();

        // 默认贴在主屏右下角
        var screens = _window.Screens;
        Screen? screen = screens.Primary ?? (screens.All.Count > 0 ? screens.All[0] : null);
        if (screen is not null)
        {
            var area = screen.WorkingArea;
            _window.Position = new PixelPoint(
                Math.Max(area.X, area.X + area.Width - (int)_window.Width - 48),
                Math.Max(area.Y, area.Y + area.Height - (int)_window.Height - 48));
        }

        _window.Closed += (_, _) => _window = null;
        _window.Show();
    }

    public static void Hide()
    {
        var window = _window;
        _window = null;
        window?.Close();
    }

    public static void ShowMainWindow()
    {
        if (Application.Current?.ApplicationLifetime is not IClassicDesktopStyleApplicationLifetime desktop)
        {
            return;
        }

        Window? main = desktop.MainWindow;
        if (main is null)
        {
            return;
        }

        main.Show();
        main.WindowState = WindowState.Normal;
        main.Activate();
    }

    public static void ExitApp()
    {
        if (Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.Shutdown();
        }
    }
}