namespace WindowsMagnet.UI;

public class TrayIcon : IDisposable
{
    private readonly NotifyIcon _notifyIcon;
    private readonly ContextMenuStrip _contextMenu;
    private bool _disposed;

    public event Action? ExitRequested;
    public event Action? SettingsRequested;

    public TrayIcon()
    {
        _contextMenu = new ContextMenuStrip();
        _contextMenu.Items.Add("Settings...", null, OnSettingsClick);
        _contextMenu.Items.Add(new ToolStripSeparator());
        _contextMenu.Items.Add("Exit", null, OnExitClick);

        _notifyIcon = new NotifyIcon
        {
            Icon = CreateIcon(),
            Visible = true,
            Text = "WindowsMagnet - Window Manager",
            ContextMenuStrip = _contextMenu
        };

        // Double-click or single-click opens settings
        _notifyIcon.MouseClick += OnTrayIconClick;
    }

    private void OnTrayIconClick(object? sender, MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Left)
        {
            SettingsRequested?.Invoke();
        }
    }

    private void OnSettingsClick(object? sender, EventArgs e)
    {
        SettingsRequested?.Invoke();
    }

    private static Icon CreateIcon()
    {
        var bitmap = new Bitmap(32, 32);
        using (var g = Graphics.FromImage(bitmap))
        {
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;
            g.Clear(Color.Transparent);

            // Black square background
            using var bgBrush = new SolidBrush(Color.FromArgb(30, 30, 30));
            g.FillRectangle(bgBrush, 0, 0, 32, 32);

            // Draw "W" in white, "M" in pear color
            using var font = new Font("Segoe UI", 11f, FontStyle.Bold);
            using var whiteBrush = new SolidBrush(Color.White);
            using var pearBrush = new SolidBrush(Color.FromArgb(229, 230, 43));

            g.DrawString("W", font, whiteBrush, 1, 6);
            g.DrawString("M", font, pearBrush, 14, 6);
        }

        var handle = bitmap.GetHicon();
        return Icon.FromHandle(handle);
    }

    private void OnExitClick(object? sender, EventArgs e)
    {
        ExitRequested?.Invoke();
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;

        _notifyIcon.Visible = false;
        _notifyIcon.Dispose();
        _contextMenu.Dispose();
    }
}
