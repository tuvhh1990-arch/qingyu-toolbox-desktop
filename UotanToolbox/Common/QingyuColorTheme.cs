using Avalonia.Media;
using SukiUI;
using SukiUI.Models;
using System.Linq;

namespace UotanToolbox.Common;

/// <summary>
/// 晴雨品牌紫：SukiUI 只内置蓝/绿/红/橙四种配色，
/// 这里注册一个自定义「晴雨紫」并按需设为当前配色。
/// </summary>
public static class QingyuColorTheme
{
    public const string Name = "晴雨紫";

    /// <summary>主色 #7C3AED，强调色 #C084FC（与官网一致）。</summary>
    public static readonly SukiColorTheme Violet =
        new(Name, Color.Parse("#7C3AED"), Color.Parse("#C084FC"));

    /// <summary>把「晴雨紫」加进配色列表（已存在则跳过）。</summary>
    public static void EnsureRegistered()
    {
        var theme = SukiTheme.GetInstance();
        if (theme.ColorThemes.All(t => t.DisplayName != Name))
        {
            theme.AddColorThemes(new[] { Violet });
        }
    }

    /// <summary>注册并立即切换到「晴雨紫」。</summary>
    public static void Apply()
    {
        EnsureRegistered();
        SukiTheme.GetInstance().ChangeColorTheme(Violet);
    }
}