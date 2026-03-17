# WindowsMagnet

A lightweight window manager for Windows, inspired by [Magnet](https://magnet.crowdcafe.com/) for macOS.

Snap windows to halves, quarters, thirds, and more using keyboard shortcuts or drag-to-edge.

## Installation

Download the latest release from the [Releases](../../releases) page and run `WindowsMagnet.exe`.

## Keyboard Shortcuts

| Action | Shortcut |
|--------|----------|
| Left Half | `Ctrl + Alt + ←` |
| Right Half | `Ctrl + Alt + →` |
| Top Half | `Ctrl + Alt + ↑` |
| Bottom Half | `Ctrl + Alt + ↓` |
| Top Left Quarter | `Ctrl + Alt + U` |
| Top Right Quarter | `Ctrl + Alt + I` |
| Bottom Left Quarter | `Ctrl + Alt + J` |
| Bottom Right Quarter | `Ctrl + Alt + K` |
| Left Third | `Ctrl + Alt + D` |
| Center Third | `Ctrl + Alt + F` |
| Right Third | `Ctrl + Alt + G` |
| Left Two-Thirds | `Ctrl + Alt + E` |
| Center Two-Thirds | `Ctrl + Alt + R` |
| Right Two-Thirds | `Ctrl + Alt + T` |
| Maximize | `Ctrl + Alt + Enter` |
| Center | `Ctrl + Alt + C` |
| Restore Original | `Ctrl + Alt + Backspace` |
| Next Display | `Ctrl + Alt + Win + →` |
| Previous Display | `Ctrl + Alt + Win + ←` |

## Drag-to-Edge

Drag any window to the screen edges to snap:
- **Left/Right edge** → Half
- **Corners** → Quarter
- **Top edge** → Maximize

## Settings

Click the tray icon to open settings where you can enable/disable "Run on startup".

## Building from Source

```bash
dotnet build
dotnet run

# Or publish a standalone exe:
dotnet publish -c Release -r win-x64 --self-contained -p:PublishSingleFile=true
```

Requires .NET 8 SDK.

## License

MIT
