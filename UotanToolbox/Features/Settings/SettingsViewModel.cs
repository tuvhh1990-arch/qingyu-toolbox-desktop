using Avalonia.Collections;
using Avalonia.Controls.Notifications;
using Avalonia.Styling;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Material.Icons;
using Newtonsoft.Json;
using SukiUI;
using SukiUI.Dialogs;
using SukiUI.Enums;
using SukiUI.Models;
using SukiUI.Toasts;
using System;
using System.Net.Http;
using System.Threading.Tasks;
using UotanToolbox.Common;
using UotanToolbox.Utilities;

namespace UotanToolbox.Features.Settings;

public partial class SettingsViewModel : MainPageBase
{
    public Action<SukiBackgroundStyle>? BackgroundStyleChanged { get; set; }
    public Action<bool>? BackgroundAnimationsChanged { get; set; }
    public Action<bool>? BackgroundTransitionsChanged { get; set; }
    public Action<string?>? CustomBackgroundStyleChanged { get; set; }

    public IAvaloniaReadOnlyList<SukiColorTheme> AvailableColors { get; }
    public IAvaloniaReadOnlyList<SukiBackgroundStyle> AvailableBackgroundStyles { get; }
    public IAvaloniaReadOnlyList<string> CustomShaders { get; } = new AvaloniaList<string> { "Space", "Weird", "Clouds" };

    public AvaloniaList<string> LanguageList { get; } = [GetTranslation("Settings_Default"), "English", "简体中文"];
    [ObservableProperty] private string _selectedLanguageList = string.Empty;

    private readonly SukiTheme _theme = SukiTheme.GetInstance();

    [ObservableProperty] private bool _isLightTheme;
    // 皮肤卡片（经典浅色 / 经典暗色 / 晴雨暗夜）
    [ObservableProperty] private bool _isLightSkin;
    [ObservableProperty] private bool _isDarkSkin;
    [ObservableProperty] private bool _isQingyuSkin;
    [ObservableProperty] private SukiBackgroundStyle _backgroundStyle;
    [ObservableProperty] private bool _backgroundAnimations;
    [ObservableProperty] private bool _backgroundTransitions;
    // 桌面小宠物开关（持久化在 Settings.Default.DesktopPet）
    [ObservableProperty] private bool _desktopPet;
    [ObservableProperty] private bool _useNative = false;
    [ObservableProperty] private bool _useDebug = false;
    [ObservableProperty] private string _currentVersion = Global.currentVersion;
    [ObservableProperty] private string _binVersion = string.Empty;
    [ObservableProperty] private string _csvPath = Global.BootPatchPath;
    [ObservableProperty] private string _backPath = Global.backup_path;
    [ObservableProperty] private string _mouZei = "@某贼\r\n提供开发思路";
    [ObservableProperty] private string _kCN = "@剧毒的KCN\r\n安装器开发";
    [ObservableProperty] private string _aCA = "@小太阳ACA\r\n依赖支持";
    private string? _customShader;
    private bool _petReady;

    private static string GetTranslation(string key)
    {
        return FeaturesHelper.GetTranslation(key);
    }

    public SettingsViewModel() : base(GetTranslation("Sidebar_Settings"), MaterialIconKind.SettingsOutline, -200)
    {
        if (UotanToolbox.Settings.Default.Language is null or "")
        {
            SelectedLanguageList = GetTranslation("Settings_Default");
        }
        else if (UotanToolbox.Settings.Default.Language == "en-US")
        {
            SelectedLanguageList = "English";
        }
        else if (UotanToolbox.Settings.Default.Language == "zh-CN")
        {
            SelectedLanguageList = "简体中文";
        }

        // load user choice for native mode
        UseNative = UotanToolbox.Settings.Default.UseNative;

        _ = CheckBinVersion();
        AvailableBackgroundStyles = new AvaloniaList<SukiBackgroundStyle>(Enum.GetValues<SukiBackgroundStyle>());
        AvailableColors = _theme.ColorThemes;
        DesktopPet = UotanToolbox.Settings.Default.DesktopPet;
        _petReady = true;

        IsLightTheme = _theme.ActiveBaseTheme == ThemeVariant.Light;
        _theme.OnBaseThemeChanged += variant =>
            IsLightTheme = variant == ThemeVariant.Light;
        if (Global.isLightThemeChanged == false)
        {
            IsLightTheme = UotanToolbox.Settings.Default.IsLightTheme;
            Global.isLightThemeChanged = true;
        }
        _theme.OnColorThemeChanged += theme =>
        {
            // TODO: Implement a way to make this correct, might need to wrap the thing in a VM, this isn't ideal.
        };
        SyncSkinCards();
    }

    /// <summary>切换皮肤：classic 经典浅色 / classic-dark 经典暗色 / qingyu 晴雨暗夜。</summary>
    public void SelectSkin(string mode)
    {
        if (mode == SkinService.Qingyu)
        {
            SkinService.Apply(SkinService.Qingyu);
        }
        else
        {
            bool light = mode != "dark";
            SkinService.Apply(SkinService.Classic);
            _theme.ChangeBaseTheme(light ? ThemeVariant.Light : ThemeVariant.Dark);
            UotanToolbox.Settings.Default.IsLightTheme = light;
        }
        SyncSkinCards();
    }

    private void SyncSkinCards()
    {
        bool qingyu = UotanToolbox.Settings.Default.UISkin == SkinService.Qingyu;
        IsQingyuSkin = qingyu;
        IsLightSkin = !qingyu && _theme.ActiveBaseTheme == ThemeVariant.Light;
        IsDarkSkin = !qingyu && !IsLightSkin;
    }

    public async Task CheckBinVersion()
    {
        BinVersion = await StringHelper.GetBinVersion();
    }

    partial void OnIsLightThemeChanged(bool value) =>
        _theme.ChangeBaseTheme(value ? ThemeVariant.Light : ThemeVariant.Dark);

    partial void OnSelectedLanguageListChanged(string value)
    {
        string? OldLanguage = null;
        if (value == GetTranslation("Settings_Default")) OldLanguage = "";
        else if (value == "English") OldLanguage = "en-US";
        else if (value == "简体中文") OldLanguage = "zh-CN";
        if (OldLanguage != UotanToolbox.Settings.Default.Language)
        {
            if (value == GetTranslation("Settings_Default")) UotanToolbox.Settings.Default.Language = "";
            else if (value == "English") UotanToolbox.Settings.Default.Language = "en-US";
            else if (value == "简体中文") UotanToolbox.Settings.Default.Language = "zh-CN";
            UotanToolbox.Settings.Default.Save();
            Global.MainToastManager.CreateToast().WithTitle($"{GetTranslation("Settings_LanguageHasBeenSet")}").WithContent(GetTranslation("Settings_RestartTheApplication")).OfType(NotificationType.Success).Dismiss().ByClicking().Dismiss().After(TimeSpan.FromSeconds(3)).Queue();
        }
    }

    [RelayCommand]
    partial void OnDesktopPetChanged(bool value)
    {
        if (!_petReady)
        {
            return;
        }

        Features.DesktopPet.PetService.SetEnabled(value);
    }

    private void SwitchToColorTheme(SukiColorTheme colorTheme)
    {
        _theme.ChangeColorTheme(colorTheme);
    }

    partial void OnUseNativeChanged(bool value)
    {
        UotanToolbox.Settings.Default.UseNative = value;
        UotanToolbox.Settings.Default.Save();
        if (value)
        {
            try
            {
                Global.MainDialogManager.CreateDialog()
                    .WithTitle(GetTranslation("Common_Warn"))
                    .OfType(NotificationType.Error)
                    .WithContent(GetTranslation("Settings_UseNativeTip"))
                    .Dismiss().ByClickingBackground().TryShow();
            }
            catch { }
        }
    }

    partial void OnUseDebugChanged(bool value)
    {
        if (value)
        {
            Environment.SetEnvironmentVariable("FASTBOOT_DEBUG", "1");
        }
        else
        {
            Environment.SetEnvironmentVariable("FASTBOOT_DEBUG", "0");
        }
    }

    partial void OnBackgroundStyleChanged(SukiBackgroundStyle value) =>
        BackgroundStyleChanged?.Invoke(value);

    partial void OnBackgroundAnimationsChanged(bool value) =>
        BackgroundAnimationsChanged?.Invoke(value);

    partial void OnBackgroundTransitionsChanged(bool value) =>
        BackgroundTransitionsChanged?.Invoke(value);

    [RelayCommand]
    private void TryCustomShader(string shaderType)
    {
        _customShader = _customShader == shaderType ? null : shaderType;
        CustomBackgroundStyleChanged?.Invoke(_customShader);
    }

    [RelayCommand]
    private void OpenURL(string url)
    {
        UrlUtilities.OpenURL(url);
    }

    [RelayCommand]
    private async Task GetUpdate()
    {
        try
        {
            UpdateChecker.UpdateInfo info = await UpdateChecker.CheckAsync();
            if (!info.HasUpdate)
            {
                Global.MainDialogManager.CreateDialog()
                      .WithTitle(GetTranslation("Common_Succ"))
                      .OfType(NotificationType.Success)
                      .WithContent(GetTranslation("Settings_UpToDate"))
                      .Dismiss().ByClickingBackground()
                      .TryShow();
                return;
            }

            Global.MainDialogManager.CreateDialog()
                  .WithTitle($"{GetTranslation("Settings_NewVersionAvailable")} {info.LatestVersion}")
                  .WithContent(string.IsNullOrWhiteSpace(info.Notes) ? info.LatestVersion : info.Notes)
                  .OfType(NotificationType.Information)
                  .WithActionButton(GetTranslation("ConnectionDialog_GetUpdate"), _ => UrlUtilities.OpenURL(UpdateChecker.ReleasePage), true)
                  .WithActionButton(GetTranslation("ConnectionDialog_Cancel"), _ => { }, true)
                  .TryShow();
        }
        catch (Exception e)
        {
            Global.MainDialogManager.CreateDialog()
                  .OfType(NotificationType.Error)
                  .WithTitle(GetTranslation("Common_Error"))
                  .WithActionButton(GetTranslation("Common_Know"), _ => { }, true)
                  .WithContent(GetTranslation("Settings_UpdateCheckFailed"))
                  .TryShow();
        }
    }
}