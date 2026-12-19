# Metric Thread Profile

A tiny, portable Windows tool for machinists who cut ISO metric threads on the lathe.
Pick a diameter and a pitch (for example **M12** and **0.75**). The program draws the thread profile with every dimension labelled and lists all values in a table.

![screenshot](docs/screenshot.png)

- **One small .exe (about 30 KB).** No installation and no internet connection needed. It runs on Windows 10 and 11 out of the box, using the .NET Framework 4 that ships with Windows.
- **Built-in data.** ISO 261 diameter/pitch combinations from M1 to M100, coarse and fine. Non-standard combinations (e.g. M12 × 0.75) are calculated as well and marked as *non-standard*.
- **Formulas** follow the ISO 68-1 basic profile.

## Download

Get `MetricThread.exe` from the [Releases](../../releases) page and double-click it.

## Shown values

| Symbol | Meaning | Formula |
|---|---|---|
| P | Pitch | |
| d = D | Major (nominal) diameter | |
| d2 = D2 | Pitch diameter | d − 0.649519·P |
| D1 | Nut minor diameter | d − 1.082532·P |
| d3 | Bolt minor (root) diameter | d − 1.226869·P |
| H | Fundamental triangle height | 0.866025·P |
| h3 | Bolt thread depth | 0.613435·P |
| H1 | Nut thread depth | 0.541266·P |
| r | Bolt root radius | 0.144338·P |
| P/8 | Crest flat width at d | 0.125·P |
| P/4 | Flat width at D1 | 0.25·P |
| Ø V max | Sharp-V peak diameter | d + 0.216506·P |
| Ø V min | Sharp-V bottom diameter | d − 1.515544·P |
| Drill | Tap drill size | ≈ D − P |
| 2·h3 | External thread: total infeed on diameter | d − d3 |
| h3/cos, H1/cos | Total compound-slide infeed at 29.5° | h3 / cos 29.5°, H1 / cos 29.5° |

Buttons: **Copy values** puts the table on the clipboard as tab-separated text. **Save image (PNG)** saves the drawing.

Values are *basic* dimensions without tolerances (6g/6H tolerance limits are not included). The drawing is not to scale: it is normalized to the pitch.

You can also start it from the command line: `MetricThread.exe M12 0.75`

## Building from source

No SDK required. Run `build.bat`. It compiles `src/MetricThread.cs` with the C# compiler included in Windows (`%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe`).

## License

[GNU GPL v3](LICENSE). You may use, copy, modify and even sell this software freely. If you distribute a modified version, or a product built on it, you must publish its complete source code under the same license.
