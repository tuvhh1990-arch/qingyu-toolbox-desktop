using Avalonia;
using System;

namespace UotanToolbox.Common;

/// <summary>
/// 皮肤管理：经典（默认浅色/暗色）与「晴雨暗夜」两套外观二选一。
/// 晴雨皮肤 = SukiUI 深色基座 + 主窗口内容层深蓝底、背景插画降为水印；
/// 具体视觉值由 MainView 绑定 MainViewModel 的皮肤属性完成。
/// </summary>
public static class SkinService
{
    public const string Classic = "classic";
    public const string Qingyu = "qingyu";

    private static bool _isQingyu;

    /// <summary>皮肤变化通知（参数：是否为晴雨暗夜）。</summary>
    public static event Action<bool>? Changed;

    public static bool IsQingyu => _isQingyu;

    /// <summary>按持久化的皮肤名恢复外观（启动时调用）。</summary>
    public static void ApplySaved()
    {
        Apply(Settings.Default.UISkin);
    }

    /// <summary>应用皮肤：classic=经典，qingyu=晴雨暗夜（会一并切到深色基座并持久化）。</summary>
    public static void Apply(string? skin)
    {
        bool qingyu = string.Equals(skin, Qingyu, StringComparison.OrdinalIgnoreCase);
        _isQingyu = qingyu;
        Changed?.Invoke(qingyu);
        if (Application.Current is not null)
        {
            SukiUI.SukiTheme.GetInstance().ChangeBaseTheme(
                qingyu ? Avalonia.Styling.ThemeVariant.Dark : Avalonia.Styling.ThemeVariant.Light);
        }
        Settings.Default.UISkin = qingyu ? Qingyu : Classic;
    }
}
