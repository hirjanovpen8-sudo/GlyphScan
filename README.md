<p align="center"><img src="docs/reveal.gif" alt="GlyphScan — a portrait revealed from top to bottom in color ASCII" width="100%"></p>

<p align="center"><b>English</b> · <a href="README.ru.md">Русский</a></p>

<h1 align="center">GlyphScan</h1>
<p align="center">Drop in an image. Watch it appear one row of characters at a time.</p>
<p align="center"><a href="https://github.com/hirjanovpen8-sudo/GlyphScan/releases/latest/download/GlyphScan-Portable.zip"><img alt="Download portable ZIP" src="https://img.shields.io/badge/Download-Portable_ZIP-70f6cb?style=for-the-badge&labelColor=20262e"></a> <a href="https://github.com/hirjanovpen8-sudo/GlyphScan/releases/latest/download/GlyphScan.exe"><img alt="Download Windows EXE" src="https://img.shields.io/badge/Windows-EXE-91caff?style=for-the-badge&labelColor=20262e"></a></p>

### Start in seconds

1. [Download the portable ZIP](https://github.com/hirjanovpen8-sudo/GlyphScan/releases/latest/download/GlyphScan-Portable.zip), extract it and run **GlyphScan.exe**. No installer, account or Python needed. The app runs offline using Windows' .NET Framework.
2. Drag in a PNG, JPEG, BMP, TIFF or GIF (first frame), paste with **Ctrl+V**, or try the built-in portrait.
3. Pick **Color**, **Mono** or **Matrix**. Try 90 characters across for bold, readable shapes, or 216 for a detailed portrait. Set the reveal to 1–30 seconds and press **R** to replay.

<img src="docs/english.png" alt="GlyphScan English interface with a completed portrait" width="100%">

### What to send

| Goal | Format | How to open it |
| --- | --- | --- |
| Copy or edit the characters | **TXT** · Ctrl+T | Use Consolas and turn off word wrap. Plain text has no color. |
| Share a finished still | **PNG** | Any image viewer. The full image is saved even if playback is paused. |
| Keep the color and animation | **HTML** | Open locally in a browser. Click to replay. No app required. |

To share the app itself, send the [release ZIP](https://github.com/hirjanovpen8-sudo/GlyphScan/releases/latest), not GitHub's source code archive. It contains just one executable.

### Keyboard

| Action | Shortcut |
| --- | --- |
| Open / paste | `Ctrl+O` / `Ctrl+V` |
| Pause or resume / restart | `Space` / `R` |
| Full screen / exit | `F11` / `Esc` |
| Save TXT / choose a format | `Ctrl+T` / `Ctrl+S` |

Switch between English and Russian in the title bar without restarting playback. The initial language follows Windows (English unless Russian).

### Build on Windows

From the repository root, run `build.cmd` for `bin\GlyphScan.exe`, or `build.cmd test` to also run the WPF rendering, localization and export checks. Uses the .NET Framework C# compiler bundled with Windows 10/11. No NuGet packages. The optional Python scripts only recreate the icon and documentation graphics.

The demo portrait of Itsuki Nakano is from *The Quintessential Quintuplets*. Artwork belongs to its respective rights holders.
