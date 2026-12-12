using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;

namespace UotanToolbox.Features.Qingyu;

public partial class QingyuView : UserControl
{
    public QingyuView()
    {
        InitializeComponent();
        DataContextChanged += (_, _) =>
        {
            if (DataContext is QingyuViewModel vm)
            {
                vm.PropertyChanged += (_, e) =>
                {
                    if (e.PropertyName != nameof(QingyuViewModel.LogText))
                    {
                        return;
                    }

                    // 只读日志框自己不会跟着滚，手动把光标挪到末尾，保证新输出可见
                    Avalonia.Threading.Dispatcher.UIThread.Post(() =>
                    {
                        LogBox.CaretIndex = LogBox.Text?.Length ?? 0;
                    });
                };
            }
        };
    }

    private void CommandBox_OnKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Key is not (Key.Enter or Key.Return))
        {
            return;
        }

        if (DataContext is QingyuViewModel vm && vm.RunCommandCommand.CanExecute(null))
        {
            vm.RunCommandCommand.Execute(null);
        }

        e.Handled = true;
    }
}
