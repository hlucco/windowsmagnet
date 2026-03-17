using WindowsMagnet.Native;

namespace WindowsMagnet.Core;

public class MonitorManager
{
    private readonly List<MonitorInfo> _monitors = new();

    public IReadOnlyList<MonitorInfo> Monitors => _monitors;

    public MonitorManager()
    {
        RefreshMonitors();
    }

    public void RefreshMonitors()
    {
        _monitors.Clear();

        Win32.EnumDisplayMonitors(IntPtr.Zero, IntPtr.Zero, (IntPtr hMonitor, IntPtr hdcMonitor, ref Win32.RECT lprcMonitor, IntPtr dwData) =>
        {
            var info = new Win32.MONITORINFO { cbSize = System.Runtime.InteropServices.Marshal.SizeOf<Win32.MONITORINFO>() };
            if (Win32.GetMonitorInfo(hMonitor, ref info))
            {
                _monitors.Add(new MonitorInfo(hMonitor, info.rcMonitor, info.rcWork, (info.dwFlags & 1) != 0));
            }
            return true;
        }, IntPtr.Zero);
    }

    public MonitorInfo? GetMonitorForWindow(IntPtr hWnd)
    {
        var hMonitor = Win32.MonitorFromWindow(hWnd, Win32.MONITOR_DEFAULTTONEAREST);
        return _monitors.FirstOrDefault(m => m.Handle == hMonitor);
    }

    public MonitorInfo? GetNextMonitor(IntPtr hWnd)
    {
        var current = GetMonitorForWindow(hWnd);
        if (current == null || _monitors.Count <= 1) return null;

        int index = _monitors.IndexOf(current);
        int nextIndex = (index + 1) % _monitors.Count;
        return _monitors[nextIndex];
    }

    public MonitorInfo? GetPreviousMonitor(IntPtr hWnd)
    {
        var current = GetMonitorForWindow(hWnd);
        if (current == null || _monitors.Count <= 1) return null;

        int index = _monitors.IndexOf(current);
        int prevIndex = (index - 1 + _monitors.Count) % _monitors.Count;
        return _monitors[prevIndex];
    }

    public MonitorInfo? GetMonitorAtPoint(int x, int y)
    {
        foreach (var monitor in _monitors)
        {
            if (x >= monitor.Bounds.Left && x < monitor.Bounds.Right &&
                y >= monitor.Bounds.Top && y < monitor.Bounds.Bottom)
            {
                return monitor;
            }
        }
        return _monitors.FirstOrDefault();
    }
}

public class MonitorInfo
{
    public IntPtr Handle { get; }
    public Win32.RECT Bounds { get; }
    public Win32.RECT WorkArea { get; }
    public bool IsPrimary { get; }

    public MonitorInfo(IntPtr handle, Win32.RECT bounds, Win32.RECT workArea, bool isPrimary)
    {
        Handle = handle;
        Bounds = bounds;
        WorkArea = workArea;
        IsPrimary = isPrimary;
    }
}
