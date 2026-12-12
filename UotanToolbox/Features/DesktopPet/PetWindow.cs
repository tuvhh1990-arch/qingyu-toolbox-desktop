using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using Avalonia.Threading;
using System;

namespace UotanToolbox.Features.DesktopPet;

/// <summary>
/// 桌面小宠物：无边框透明置顶窗口，显示晴雨吉祥物。
/// 左键拖动、双击显示主界面、右键菜单可隐藏或退出。
/// </summary>
public partial class PetWindow : Window
{
    private readonly DispatcherTimer _bobTimer;
    private TranslateTransform? _bob;
    private double _phase;

    public PetWindow()
    {
        InitializeComponent();

        if (Pet is not null)
        {
            try
            {
                Pet.Source = new Bitmap(AssetLoader.Open(new Uri("avares://QingyuToolbox/Assets/mascot.png")));
            }
            catch
            {
                // 资源缺失时保持空图，不影响窗口本身
            }
        }

        _bob = Pet?.RenderTransform as TranslateTransform;
        BuildMenu();
        _bobTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(50) };
        _bobTimer.Tick += (_, _) =>
        {
            _phase += 0.09;
            if (_bob is not null)
            {
                _bob.Y = Math.Sin(_phase) * 4.5;
            }
        };
        _bobTimer.Start();
    }

    /// <summary>右键菜单：打开主界面 / 隐藏 / 退出。</summary>
    private void BuildMenu()
    {
        var flyout = new MenuFlyout();

        var open = new MenuItem { Header = "打开晴雨工具箱" };
        open.Click += (_, _) => PetService.ShowMainWindow();

        var hide = new MenuItem { Header = "隐藏小宠物" };
        hide.Click += (_, _) => PetService.SetEnabled(false);

        var exit = new MenuItem { Header = "退出程序" };
        exit.Click += (_, _) => PetService.ExitApp();

        flyout.Items.Add(open);
        flyout.Items.Add(hide);
        flyout.Items.Add(new Separator());
        flyout.Items.Add(exit);

        if (HitArea is not null)
        {
            HitArea.ContextFlyout = flyout;
        }
    }

    private void OnPetPressed(object? sender, PointerPressedEventArgs e)
    {
        var point = e.GetCurrentPoint(this);
        if (point.Properties.IsRightButtonPressed)
        {
            return;
        }

        if (e.ClickCount >= 2)
        {
            PetService.ShowMainWindow();
            return;
        }

        BeginMoveDrag(e);
    }

    protected override void OnClosed(EventArgs e)
    {
        _bobTimer.Stop();
        base.OnClosed(e);
    }
}