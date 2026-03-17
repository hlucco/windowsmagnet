using WindowsMagnet.Core;
using WindowsMagnet.Models;
using WindowsMagnet.Native;
using WindowsMagnet.UI;

namespace WindowsMagnet;

public class App : Form
{
    private readonly MonitorManager _monitorManager;
    private readonly WindowManager _windowManager;
    private readonly HotkeyManager _hotkeyManager;
    private readonly DragSnapManager _dragSnapManager;
    private readonly TrayIcon _trayIcon;
    private readonly SnapPreviewOverlay _overlay;
    private SettingsForm? _settingsForm;

    public App()
    {
        // Make form invisible (we only need it for message loop)
        ShowInTaskbar = false;
        WindowState = FormWindowState.Minimized;
        FormBorderStyle = FormBorderStyle.None;
        Opacity = 0;
        Size = new Size(0, 0);

        // Initialize managers
        _monitorManager = new MonitorManager();
        _windowManager = new WindowManager(_monitorManager);
        _overlay = new SnapPreviewOverlay();
        _hotkeyManager = new HotkeyManager(Handle);
        _dragSnapManager = new DragSnapManager(_monitorManager, _windowManager, _overlay);
        _trayIcon = new TrayIcon();

        // Wire up events
        _hotkeyManager.HotkeyPressed += OnHotkeyPressed;
        _trayIcon.ExitRequested += OnExitRequested;
        _trayIcon.SettingsRequested += OnSettingsRequested;

        // Start services
        _hotkeyManager.RegisterDefaultHotkeys();
        _dragSnapManager.Start();

        // Listen for display changes
        SystemEvents_DisplaySettingsChanged(null, EventArgs.Empty);
        Microsoft.Win32.SystemEvents.DisplaySettingsChanged += SystemEvents_DisplaySettingsChanged;
    }

    private void SystemEvents_DisplaySettingsChanged(object? sender, EventArgs e)
    {
        _monitorManager.RefreshMonitors();
    }

    protected override void WndProc(ref Message m)
    {
        if (m.Msg == Win32.WM_HOTKEY)
        {
            int id = m.WParam.ToInt32();
            _hotkeyManager.ProcessHotkey(id);
        }
        base.WndProc(ref m);
    }

    private void OnHotkeyPressed(HotkeyBinding binding)
    {
        var hWnd = _windowManager.GetActiveWindow();
        if (hWnd == IntPtr.Zero || hWnd == Handle) return;

        switch (binding.Action)
        {
            case HotkeyAction.SnapToZone when binding.ZoneType.HasValue:
                _windowManager.SnapToZone(hWnd, binding.ZoneType.Value);
                break;

            case HotkeyAction.Restore:
                _windowManager.RestoreWindow(hWnd);
                break;

            case HotkeyAction.NextDisplay:
                _windowManager.MoveToNextMonitor(hWnd);
                break;

            case HotkeyAction.PreviousDisplay:
                _windowManager.MoveToPreviousMonitor(hWnd);
                break;
        }
    }

    private void OnSettingsRequested()
    {
        if (_settingsForm != null && !_settingsForm.IsDisposed)
        {
            _settingsForm.BringToFront();
            _settingsForm.Activate();
            return;
        }

        _settingsForm = new SettingsForm();
        _settingsForm.Show();
    }

    private void OnExitRequested()
    {
        Application.Exit();
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        Microsoft.Win32.SystemEvents.DisplaySettingsChanged -= SystemEvents_DisplaySettingsChanged;
        _dragSnapManager.Dispose();
        _hotkeyManager.Dispose();
        _trayIcon.Dispose();
        _overlay.Dispose();
        base.OnFormClosing(e);
    }

    protected override void SetVisibleCore(bool value)
    {
        // Prevent form from being shown
        base.SetVisibleCore(false);
    }
}
