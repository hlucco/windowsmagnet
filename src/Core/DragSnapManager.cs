using WindowsMagnet.Models;
using WindowsMagnet.Native;
using WindowsMagnet.UI;

namespace WindowsMagnet.Core;

public class DragSnapManager : IDisposable
{
    private readonly MonitorManager _monitorManager;
    private readonly WindowManager _windowManager;
    private readonly SnapPreviewOverlay _overlay;

    private IntPtr _hookId = IntPtr.Zero;
    private Win32.LowLevelMouseProc? _hookProc;

    private bool _isDragging;
    private IntPtr _draggedWindow = IntPtr.Zero;
    private SnapZoneType? _currentZone;

    private const int EdgeThreshold = 10;
    private const int CornerSize = 100;

    private bool _disposed;

    public DragSnapManager(MonitorManager monitorManager, WindowManager windowManager, SnapPreviewOverlay overlay)
    {
        _monitorManager = monitorManager;
        _windowManager = windowManager;
        _overlay = overlay;
    }

    public void Start()
    {
        if (_hookId != IntPtr.Zero) return;

        _hookProc = HookCallback;
        _hookId = Win32.SetWindowsHookEx(
            Win32.WH_MOUSE_LL,
            _hookProc,
            Win32.GetModuleHandle(null),
            0
        );
    }

    public void Stop()
    {
        if (_hookId != IntPtr.Zero)
        {
            Win32.UnhookWindowsHookEx(_hookId);
            _hookId = IntPtr.Zero;
        }
    }

    private IntPtr HookCallback(int nCode, IntPtr wParam, IntPtr lParam)
    {
        if (nCode >= 0)
        {
            var hookStruct = System.Runtime.InteropServices.Marshal.PtrToStructure<Win32.MSLLHOOKSTRUCT>(lParam);
            int msg = wParam.ToInt32();

            switch (msg)
            {
                case Win32.WM_LBUTTONDOWN:
                    HandleMouseDown(hookStruct.pt);
                    break;

                case Win32.WM_MOUSEMOVE:
                    if (_isDragging)
                    {
                        HandleMouseMove(hookStruct.pt);
                    }
                    break;

                case Win32.WM_LBUTTONUP:
                    if (_isDragging)
                    {
                        HandleMouseUp(hookStruct.pt);
                    }
                    break;
            }
        }

        return Win32.CallNextHookEx(_hookId, nCode, wParam, lParam);
    }

    private void HandleMouseDown(Win32.POINT pt)
    {
        var hWnd = Win32.GetForegroundWindow();
        if (hWnd == IntPtr.Zero || !_windowManager.IsValidWindow(hWnd)) return;

        if (Win32.GetWindowRect(hWnd, out var rect))
        {
            // Check if click is on title bar area (top ~30 pixels of window)
            if (pt.Y >= rect.Top && pt.Y <= rect.Top + 30 &&
                pt.X >= rect.Left && pt.X <= rect.Right)
            {
                _isDragging = true;
                _draggedWindow = hWnd;
                _currentZone = null;
            }
        }
    }

    private void HandleMouseMove(Win32.POINT pt)
    {
        if (!_isDragging || _draggedWindow == IntPtr.Zero) return;

        var monitor = _monitorManager.GetMonitorAtPoint(pt.X, pt.Y);
        if (monitor == null) return;

        var zone = DetectZone(pt, monitor);

        if (zone != _currentZone)
        {
            _currentZone = zone;

            if (zone.HasValue)
            {
                var snapZone = SnapZone.FromWorkArea(monitor.WorkArea, zone.Value);
                _overlay.Show(snapZone);
            }
            else
            {
                _overlay.Hide();
            }
        }
    }

    private void HandleMouseUp(Win32.POINT pt)
    {
        if (!_isDragging) return;

        _overlay.Hide();

        if (_currentZone.HasValue && _draggedWindow != IntPtr.Zero)
        {
            _windowManager.SnapToZone(_draggedWindow, _currentZone.Value);
        }

        _isDragging = false;
        _draggedWindow = IntPtr.Zero;
        _currentZone = null;
    }

    private SnapZoneType? DetectZone(Win32.POINT pt, MonitorInfo monitor)
    {
        var work = monitor.WorkArea;

        bool nearLeft = pt.X <= work.Left + EdgeThreshold;
        bool nearRight = pt.X >= work.Right - EdgeThreshold;
        bool nearTop = pt.Y <= work.Top + EdgeThreshold;
        bool nearBottom = pt.Y >= work.Bottom - EdgeThreshold;

        bool inTopCorner = pt.Y <= work.Top + CornerSize;
        bool inBottomCorner = pt.Y >= work.Bottom - CornerSize;
        bool inLeftCorner = pt.X <= work.Left + CornerSize;
        bool inRightCorner = pt.X >= work.Right - CornerSize;

        // Corners first
        if (nearLeft && inTopCorner) return SnapZoneType.TopLeftQuarter;
        if (nearLeft && inBottomCorner) return SnapZoneType.BottomLeftQuarter;
        if (nearRight && inTopCorner) return SnapZoneType.TopRightQuarter;
        if (nearRight && inBottomCorner) return SnapZoneType.BottomRightQuarter;

        // Edges
        if (nearLeft) return SnapZoneType.LeftHalf;
        if (nearRight) return SnapZoneType.RightHalf;
        if (nearTop) return SnapZoneType.Maximize;

        return null;
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        Stop();
    }
}
