using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;

namespace Proyecto.Services;

/// <summary>
/// Cuadro de mensaje básico hecho con controles Avalonia puro
/// (sin dependencias externas de MessageBox).
/// </summary>
public static class SimpleMessageBox
{
    public static async Task Show(Window owner, string title, string message)
    {
        bool _  = await BuildWindow(owner, title, message, confirm: false);
    }

    public static async Task<bool> ShowConfirm(Window owner, string title, string message)
    {
        return await BuildWindow(owner, title, message, confirm: true);
    }

    private static Task<bool> BuildWindow(Window owner, string title, string message, bool confirm)
    {
        var tcs = new TaskCompletionSource<bool>();

        var win = new Window
        {
            Title                    = title,
            Width                    = 420,
            SizeToContent            = SizeToContent.Height,
            WindowStartupLocation    = WindowStartupLocation.CenterOwner,
            CanResize                = false,
            ShowInTaskbar            = false,
        };

        var txt = new TextBlock
        {
            Text        = message,
            TextWrapping= TextWrapping.Wrap,
            Margin      = new Thickness(20, 20, 20, 12),
        };

        var btnPanel = new StackPanel
        {
            Orientation     = Orientation.Horizontal,
            HorizontalAlignment = HorizontalAlignment.Center,
            Spacing         = 12,
            Margin          = new Thickness(0, 0, 0, 16),
        };

        var btnOk = new Button { Content = "Aceptar", MinWidth = 80 };
        btnOk.Click += (_, __) => { tcs.TrySetResult(true);  win.Close(); };
        btnPanel.Children.Add(btnOk);

        if (confirm)
        {
            var btnNo = new Button { Content = "Cancelar", MinWidth = 80 };
            btnNo.Click += (_, __) => { tcs.TrySetResult(false); win.Close(); };
            btnPanel.Children.Add(btnNo);
        }

        win.Content = new StackPanel { Children = { txt, btnPanel } };
        win.Closed += (_, __) => tcs.TrySetResult(false);

        _ = win.ShowDialog(owner);
        return tcs.Task;
    }
}
