using System.Collections.Concurrent;
using WindowsMagnet.Models;
using WindowsMagnet.Native;

namespace WindowsMagnet.Core;

public class WindowManager
{
    private readonly MonitorManager _monitorManager;
    private readonly ConcurrentDictionary<IntPtr, WindowState> _savedStates = new();

    public WindowManager(MonitorManager monitorManager)
    {
        _monitorManager = monitorManager;
    }

    public IntPtr GetActiveWindow()
    {
        return Win32.GetForegroundWindow();
    }

    public bool IsValidWindow(IntPtr hWnd)
    {
        if (hWnd == IntPtr.Zero) return false;
        if (!Win32.IsWindowVisible(hWnd)) return false;

        int style = Win32.GetWindowLong(hWnd, Win32.GWL_STYLE);
        int exStyle = Win32.GetWindowLong(hWnd, Win32.GWL_EXSTYLE);

        // Skip tool windows
        if ((exStyle & (int)Win32.WS_EX_TOOLWINDOW) != 0) return false;

        // Must be resizable
        if ((style & (int)Win32.WS_SIZEBOX) == 0) return false;

        return true;
    }

    public Win32.RECT? GetWindowRect(IntPtr hWnd)
    {
        if (Win32.GetWindowRect(hWnd, out var rect))
        {
            return rect;
        }
        return null;
    }

    public void SaveWindowState(IntPtr hWnd)
    {
        if (hWnd == IntPtr.Zero) return;

        // Don't overwrite if we already have a saved state
        if (_savedStates.ContainsKey(hWnd)) return;

        if (Win32.GetWindowRect(hWnd, out var rect))
        {
            _savedStates[hWnd] = new WindowState(hWnd, rect);
        }
    }

    public WindowState? GetSavedState(IntPtr hWnd)
    {
        _savedStates.TryGetValue(hWnd, out var state);
        return state;
    }

    public void ClearSavedState(IntPtr hWnd)
    {
        _savedStates.TryRemove(hWnd, out _);
    }

    public bool SnapToZone(IntPtr hWnd, SnapZoneType zoneType)
    {
        if (!IsValidWindow(hWnd)) return false;

        var monitor = _monitorManager.GetMonitorForWindow(hWnd);
        if (monitor == null) return false;

        // Save current state before snapping
        SaveWindowState(hWnd);

        // Restore window if maximized
        if (Win32.IsZoomed(hWnd))
        {
            Win32.ShowWindow(hWnd, Win32.SW_RESTORE);
        }

        // Get original dimensions for center calculation
        int? origWidth = null;
        int? origHeight = null;
        if (zoneType == SnapZoneType.Center)
        {
            var savedState = GetSavedState(hWnd);
            if (savedState != null)
            {
                origWidth = savedState.OriginalRect.Width;
                origHeight = savedState.OriginalRect.Height;
            }
        }

        var zone = SnapZone.FromWorkArea(monitor.WorkArea, zoneType, origWidth, origHeight);

        return Win32.SetWindowPos(
            hWnd,
            IntPtr.Zero,
            zone.X,
            zone.Y,
            zone.Width,
            zone.Height,
            Win32.SWP_NOZORDER | Win32.SWP_NOACTIVATE | Win32.SWP_FRAMECHANGED
        );
    }

    public bool RestoreWindow(IntPtr hWnd)
    {
        var savedState = GetSavedState(hWnd);
        if (savedState == null) return false;

        var rect = savedState.OriginalRect;
        var result = Win32.SetWindowPos(
            hWnd,
            IntPtr.Zero,
            rect.Left,
            rect.Top,
            rect.Width,
            rect.Height,
            Win32.SWP_NOZORDER | Win32.SWP_NOACTIVATE | Win32.SWP_FRAMECHANGED
        );

        if (result)
        {
            ClearSavedState(hWnd);
        }

        return result;
    }

    public bool MoveToMonitor(IntPtr hWnd, MonitorInfo targetMonitor)
    {
        if (!IsValidWindow(hWnd)) return false;

        var currentMonitor = _monitorManager.GetMonitorForWindow(hWnd);
        if (currentMonitor == null) return false;

        if (Win32.GetWindowRect(hWnd, out var currentRect))
        {
            // Calculate relative position on current monitor
            var srcWork = currentMonitor.WorkArea;
            var dstWork = targetMonitor.WorkArea;

            double relX = (double)(currentRect.Left - srcWork.Left) / srcWork.Width;
            double relY = (double)(currentRect.Top - srcWork.Top) / srcWork.Height;
            double relW = (double)currentRect.Width / srcWork.Width;
            double relH = (double)currentRect.Height / srcWork.Height;

            // Apply to target monitor
            int newX = dstWork.Left + (int)(relX * dstWork.Width);
            int newY = dstWork.Top + (int)(relY * dstWork.Height);
            int newW = (int)(relW * dstWork.Width);
            int newH = (int)(relH * dstWork.Height);

            return Win32.SetWindowPos(
                hWnd,
                IntPtr.Zero,
                newX,
                newY,
                newW,
                newH,
                Win32.SWP_NOZORDER | Win32.SWP_NOACTIVATE | Win32.SWP_FRAMECHANGED
            );
        }

        return false;
    }

    public bool MoveToNextMonitor(IntPtr hWnd)
    {
        var nextMonitor = _monitorManager.GetNextMonitor(hWnd);
        if (nextMonitor == null) return false;
        return MoveToMonitor(hWnd, nextMonitor);
    }

    public bool MoveToPreviousMonitor(IntPtr hWnd)
    {
        var prevMonitor = _monitorManager.GetPreviousMonitor(hWnd);
        if (prevMonitor == null) return false;
        return MoveToMonitor(hWnd, prevMonitor);
    }
}
