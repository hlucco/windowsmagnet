using WindowsMagnet.Models;
using WindowsMagnet.Native;

namespace WindowsMagnet.Core;

public class HotkeyManager : IDisposable
{
    private readonly IntPtr _hWnd;
    private readonly List<HotkeyBinding> _bindings = new();
    private bool _disposed;

    public event Action<HotkeyBinding>? HotkeyPressed;

    public HotkeyManager(IntPtr hWnd)
    {
        _hWnd = hWnd;
    }

    public void RegisterDefaultHotkeys()
    {
        // Ctrl + Alt + Arrow keys for halves
        RegisterHotkey(1, Win32.MOD_CONTROL | Win32.MOD_ALT, Win32.VK_LEFT, SnapZoneType.LeftHalf);
        RegisterHotkey(2, Win32.MOD_CONTROL | Win32.MOD_ALT, Win32.VK_RIGHT, SnapZoneType.RightHalf);
        RegisterHotkey(3, Win32.MOD_CONTROL | Win32.MOD_ALT, Win32.VK_UP, SnapZoneType.TopHalf);
        RegisterHotkey(4, Win32.MOD_CONTROL | Win32.MOD_ALT, Win32.VK_DOWN, SnapZoneType.BottomHalf);

        // Ctrl + Alt + Enter for maximize
        RegisterHotkey(5, Win32.MOD_CONTROL | Win32.MOD_ALT, Win32.VK_RETURN, SnapZoneType.Maximize);

        // Ctrl + Alt + C for center
        RegisterHotkey(6, Win32.MOD_CONTROL | Win32.MOD_ALT, Win32.VK_C, SnapZoneType.Center);

        // Ctrl + Alt + U/I/J/K for quarters
        RegisterHotkey(7, Win32.MOD_CONTROL | Win32.MOD_ALT, Win32.VK_U, SnapZoneType.TopLeftQuarter);
        RegisterHotkey(8, Win32.MOD_CONTROL | Win32.MOD_ALT, Win32.VK_I, SnapZoneType.TopRightQuarter);
        RegisterHotkey(9, Win32.MOD_CONTROL | Win32.MOD_ALT, Win32.VK_J, SnapZoneType.BottomLeftQuarter);
        RegisterHotkey(10, Win32.MOD_CONTROL | Win32.MOD_ALT, Win32.VK_K, SnapZoneType.BottomRightQuarter);

        // Ctrl + Alt + Backspace for restore
        RegisterHotkey(11, Win32.MOD_CONTROL | Win32.MOD_ALT, Win32.VK_BACK, HotkeyAction.Restore);

        // Ctrl + Alt + Win + Arrow for display switching
        RegisterHotkey(12, Win32.MOD_CONTROL | Win32.MOD_ALT | Win32.MOD_WIN, Win32.VK_RIGHT, HotkeyAction.NextDisplay);
        RegisterHotkey(13, Win32.MOD_CONTROL | Win32.MOD_ALT | Win32.MOD_WIN, Win32.VK_LEFT, HotkeyAction.PreviousDisplay);

        // Ctrl + Alt + D/F/G for thirds
        RegisterHotkey(14, Win32.MOD_CONTROL | Win32.MOD_ALT, Win32.VK_D, SnapZoneType.LeftThird);
        RegisterHotkey(15, Win32.MOD_CONTROL | Win32.MOD_ALT, Win32.VK_F, SnapZoneType.CenterThird);
        RegisterHotkey(16, Win32.MOD_CONTROL | Win32.MOD_ALT, Win32.VK_G, SnapZoneType.RightThird);

        // Ctrl + Alt + E/R/T for two-thirds
        RegisterHotkey(17, Win32.MOD_CONTROL | Win32.MOD_ALT, Win32.VK_E, SnapZoneType.LeftTwoThirds);
        RegisterHotkey(18, Win32.MOD_CONTROL | Win32.MOD_ALT, Win32.VK_R, SnapZoneType.CenterTwoThirds);
        RegisterHotkey(19, Win32.MOD_CONTROL | Win32.MOD_ALT, Win32.VK_T, SnapZoneType.RightTwoThirds);
    }

    private void RegisterHotkey(int id, uint modifiers, uint key, SnapZoneType zoneType)
    {
        if (Win32.RegisterHotKey(_hWnd, id, modifiers | Win32.MOD_NOREPEAT, key))
        {
            _bindings.Add(new HotkeyBinding(id, modifiers, key, zoneType));
        }
    }

    private void RegisterHotkey(int id, uint modifiers, uint key, HotkeyAction action)
    {
        if (Win32.RegisterHotKey(_hWnd, id, modifiers | Win32.MOD_NOREPEAT, key))
        {
            _bindings.Add(new HotkeyBinding(id, modifiers, key, action));
        }
    }

    public void ProcessHotkey(int id)
    {
        var binding = _bindings.FirstOrDefault(b => b.Id == id);
        if (binding != null)
        {
            HotkeyPressed?.Invoke(binding);
        }
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;

        foreach (var binding in _bindings)
        {
            Win32.UnregisterHotKey(_hWnd, binding.Id);
        }
        _bindings.Clear();
    }
}
