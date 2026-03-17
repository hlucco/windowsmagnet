using WindowsMagnet.Native;

namespace WindowsMagnet.Models;

public class WindowState
{
    public IntPtr Handle { get; }
    public Win32.RECT OriginalRect { get; }
    public DateTime SavedAt { get; }

    public WindowState(IntPtr handle, Win32.RECT rect)
    {
        Handle = handle;
        OriginalRect = rect;
        SavedAt = DateTime.UtcNow;
    }
}
