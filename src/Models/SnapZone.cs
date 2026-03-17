namespace WindowsMagnet.Models;

public enum SnapZoneType
{
    LeftHalf,
    RightHalf,
    TopHalf,
    BottomHalf,
    TopLeftQuarter,
    TopRightQuarter,
    BottomLeftQuarter,
    BottomRightQuarter,
    Maximize,
    Center,
    Restore,
    // Thirds
    LeftThird,
    CenterThird,
    RightThird,
    // Two-Thirds
    LeftTwoThirds,
    CenterTwoThirds,
    RightTwoThirds
}

public readonly struct SnapZone
{
    public int X { get; init; }
    public int Y { get; init; }
    public int Width { get; init; }
    public int Height { get; init; }
    public SnapZoneType Type { get; init; }

    public SnapZone(int x, int y, int width, int height, SnapZoneType type)
    {
        X = x;
        Y = y;
        Width = width;
        Height = height;
        Type = type;
    }

    public static SnapZone FromWorkArea(Native.Win32.RECT workArea, SnapZoneType type, int? originalWidth = null, int? originalHeight = null)
    {
        int x = workArea.Left;
        int y = workArea.Top;
        int w = workArea.Width;
        int h = workArea.Height;

        return type switch
        {
            SnapZoneType.LeftHalf => new SnapZone(x, y, w / 2, h, type),
            SnapZoneType.RightHalf => new SnapZone(x + w / 2, y, w / 2, h, type),
            SnapZoneType.TopHalf => new SnapZone(x, y, w, h / 2, type),
            SnapZoneType.BottomHalf => new SnapZone(x, y + h / 2, w, h / 2, type),
            SnapZoneType.TopLeftQuarter => new SnapZone(x, y, w / 2, h / 2, type),
            SnapZoneType.TopRightQuarter => new SnapZone(x + w / 2, y, w / 2, h / 2, type),
            SnapZoneType.BottomLeftQuarter => new SnapZone(x, y + h / 2, w / 2, h / 2, type),
            SnapZoneType.BottomRightQuarter => new SnapZone(x + w / 2, y + h / 2, w / 2, h / 2, type),
            SnapZoneType.Maximize => new SnapZone(x, y, w, h, type),
            SnapZoneType.Center => new SnapZone(
                x + (w - (originalWidth ?? w * 2 / 3)) / 2,
                y + (h - (originalHeight ?? h * 2 / 3)) / 2,
                originalWidth ?? w * 2 / 3,
                originalHeight ?? h * 2 / 3,
                type),
            // Thirds
            SnapZoneType.LeftThird => new SnapZone(x, y, w / 3, h, type),
            SnapZoneType.CenterThird => new SnapZone(x + w / 3, y, w / 3, h, type),
            SnapZoneType.RightThird => new SnapZone(x + 2 * w / 3, y, w / 3, h, type),
            // Two-Thirds
            SnapZoneType.LeftTwoThirds => new SnapZone(x, y, 2 * w / 3, h, type),
            SnapZoneType.CenterTwoThirds => new SnapZone(x + w / 6, y, 2 * w / 3, h, type),
            SnapZoneType.RightTwoThirds => new SnapZone(x + w / 3, y, 2 * w / 3, h, type),
            _ => new SnapZone(x, y, w, h, type)
        };
    }
}
