namespace WindowsMagnet.Models;

public class HotkeyBinding
{
    public int Id { get; }
    public uint Modifiers { get; }
    public uint Key { get; }
    public SnapZoneType? ZoneType { get; }
    public HotkeyAction Action { get; }

    public HotkeyBinding(int id, uint modifiers, uint key, SnapZoneType zoneType)
    {
        Id = id;
        Modifiers = modifiers;
        Key = key;
        ZoneType = zoneType;
        Action = HotkeyAction.SnapToZone;
    }

    public HotkeyBinding(int id, uint modifiers, uint key, HotkeyAction action)
    {
        Id = id;
        Modifiers = modifiers;
        Key = key;
        ZoneType = null;
        Action = action;
    }
}

public enum HotkeyAction
{
    SnapToZone,
    NextDisplay,
    PreviousDisplay,
    Restore
}
