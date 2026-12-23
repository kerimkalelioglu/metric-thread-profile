# Metric Thread Profile

A tiny, portable Windows tool for machinists who cut ISO metric threads on the lathe.
Pick a diameter and a pitch (for example **M12** and **0.75**). The program draws the thread profile with every dimension labelled and lists all values in a table.

![screenshot](docs/screenshot.png)

- **One small .exe (about 30 KB).** No installation and no internet connection needed. It runs on Windows 10 and 11 out of the box, using the .NET Framework 4 that ships with Windows.
- **Built-in data.** ISO 261 diameter/pitch combinations from M1 to M100, coarse and fine. Non-standard combinations (e.g. M12 × 0.75) are calculated as well and marked as *non-standard*.
- **Formulas** follow the ISO 68-1 basic profile.
- Sister programs: [Module Gear](https://github.com/kerimkalelioglu/module-gear) and [Module Worm](https://github.com/kerimkalelioglu/module-worm).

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

### Tolerances 6g / 6H (ISO 965)

For every thread the program also gives the limits of size for tolerance classes **6g** (external thread / bolt) and **6H** (internal thread / nut), medium tolerance quality and normal length of engagement:

- 6g: es, d max/min, d2 max/min, d3 min (rounded root)
- 6H: D1 min/max, D2 min/max, D min

These come from the ISO 965-1 tables of fundamental deviations and tolerances (es, Td, Td2, TD1, TD2), which are built into the program. They were checked against the published ISO 965-2 / ASME B1.13M limits of sizes: all 500 reference values from M1.6 to M100 match. For combinations with no tabulated tolerance (non-standard pitches or diameters), the program uses the ISO 965-1 formulas, rounds to the R40 series, and labels the result as approximate (≈).

The drawing is not to scale: it is normalized to the pitch.

You can also start it from the command line: `MetricThread.exe M12 0.75`

## Building from source

No SDK required. Run `build.bat`. It compiles `src/MetricThread.cs` with the C# compiler included in Windows (`%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe`).

## License

[GNU GPL v3](LICENSE). You may use, copy, modify and even sell this software freely. If you distribute a modified version, or a product built on it, you must publish its complete source code under the same license.
