using WindowsMagnet.Config;

namespace WindowsMagnet.UI;

public class SettingsForm : Form
{
    private readonly CheckBox _startupCheckbox;
    private readonly Label _titleLabel;
    private readonly Label _versionLabel;
    private readonly GroupBox _startupGroup;
    private readonly GroupBox _hotkeysGroup;
    private readonly Button _closeButton;

    public SettingsForm()
    {
        Text = "WindowsMagnet Settings";
        Size = new Size(420, 520);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.FromArgb(32, 32, 32);
        ForeColor = Color.White;
        Font = new Font("Segoe UI", 9f);

        // Title
        _titleLabel = new Label
        {
            Text = "WindowsMagnet",
            Font = new Font("Segoe UI", 18f, FontStyle.Bold),
            ForeColor = Color.FromArgb(0, 120, 215),
            AutoSize = true,
            Location = new Point(20, 15)
        };
        Controls.Add(_titleLabel);

        _versionLabel = new Label
        {
            Text = "Window Manager for Windows",
            Font = new Font("Segoe UI", 9f),
            ForeColor = Color.Gray,
            AutoSize = true,
            Location = new Point(22, 48)
        };
        Controls.Add(_versionLabel);

        // Startup group
        _startupGroup = new GroupBox
        {
            Text = "Startup",
            ForeColor = Color.White,
            Location = new Point(20, 80),
            Size = new Size(360, 70)
        };
        Controls.Add(_startupGroup);

        _startupCheckbox = new CheckBox
        {
            Text = "Run WindowsMagnet on Windows startup",
            AutoSize = true,
            Location = new Point(15, 28),
            ForeColor = Color.White,
            Checked = StartupManager.IsStartupEnabled()
        };
        _startupCheckbox.CheckedChanged += OnStartupCheckboxChanged;
        _startupGroup.Controls.Add(_startupCheckbox);

        // Hotkeys group
        _hotkeysGroup = new GroupBox
        {
            Text = "Keyboard Shortcuts",
            ForeColor = Color.White,
            Location = new Point(20, 160),
            Size = new Size(360, 270)
        };
        Controls.Add(_hotkeysGroup);

        var hotkeys = new[]
        {
            ("Ctrl + Alt + Arrows", "Snap to halves"),
            ("Ctrl + Alt + U / I / J / K", "Snap to quarters"),
            ("Ctrl + Alt + D / F / G", "Snap to thirds"),
            ("Ctrl + Alt + E / R / T", "Snap to two-thirds"),
            ("Ctrl + Alt + Enter", "Maximize"),
            ("Ctrl + Alt + C", "Center window"),
            ("Ctrl + Alt + Backspace", "Restore original"),
            ("Ctrl + Alt + Win + Arrows", "Move to display"),
        };

        int y = 25;
        foreach (var (shortcut, description) in hotkeys)
        {
            var shortcutLabel = new Label
            {
                Text = shortcut,
                Font = new Font("Consolas", 9f),
                ForeColor = Color.FromArgb(0, 180, 255),
                Location = new Point(15, y),
                Size = new Size(180, 20)
            };
            _hotkeysGroup.Controls.Add(shortcutLabel);

            var descLabel = new Label
            {
                Text = description,
                ForeColor = Color.LightGray,
                Location = new Point(200, y),
                Size = new Size(150, 20)
            };
            _hotkeysGroup.Controls.Add(descLabel);

            y += 28;
        }

        // Close button
        _closeButton = new Button
        {
            Text = "Close",
            Size = new Size(100, 35),
            Location = new Point(280, 440),
            BackColor = Color.FromArgb(60, 60, 60),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand
        };
        _closeButton.FlatAppearance.BorderColor = Color.FromArgb(80, 80, 80);
        _closeButton.Click += (s, e) => Close();
        Controls.Add(_closeButton);

        // Handle Escape to close
        KeyPreview = true;
        KeyDown += (s, e) =>
        {
            if (e.KeyCode == Keys.Escape)
                Close();
        };
    }

    private void OnStartupCheckboxChanged(object? sender, EventArgs e)
    {
        StartupManager.SetStartupEnabled(_startupCheckbox.Checked);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        // Draw subtle border
        using var pen = new Pen(Color.FromArgb(60, 60, 60), 1);
        e.Graphics.DrawRectangle(pen, 0, 0, Width - 1, Height - 1);
    }
}
