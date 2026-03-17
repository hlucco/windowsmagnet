using WindowsMagnet.Models;

namespace WindowsMagnet.UI;

public class SnapPreviewOverlay : Form
{
    public SnapPreviewOverlay()
    {
        FormBorderStyle = FormBorderStyle.None;
        ShowInTaskbar = false;
        TopMost = true;
        StartPosition = FormStartPosition.Manual;
        BackColor = Color.FromArgb(0, 120, 215);
        Opacity = 0.3;

        // Make click-through
        SetStyle(ControlStyles.SupportsTransparentBackColor, true);
    }

    protected override CreateParams CreateParams
    {
        get
        {
            var cp = base.CreateParams;
            cp.ExStyle |= 0x80000; // WS_EX_LAYERED
            cp.ExStyle |= 0x20;    // WS_EX_TRANSPARENT (click-through)
            cp.ExStyle |= 0x80;    // WS_EX_TOOLWINDOW (hide from taskbar/alt-tab)
            return cp;
        }
    }

    public void Show(SnapZone zone)
    {
        Location = new Point(zone.X, zone.Y);
        Size = new Size(zone.Width, zone.Height);

        if (!Visible)
        {
            Show();
        }
    }

    public new void Hide()
    {
        if (Visible)
        {
            base.Hide();
        }
    }
}
