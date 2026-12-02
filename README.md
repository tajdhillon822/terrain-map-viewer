# Terrain Map Viewer (C# / Windows Forms)

A Windows Forms app that loads a terrain map from a CSV file, validates every line, reports the lines it rejects, and draws the result on a 26 x 50 tile grid colour-coded by terrain type. Originally written for a university programming exercise.

![LargeMap.csv loaded in the viewer](docs/reference-largemap.jpg)

*Reference output for `LargeMap.csv`: the map on the left, the loaded tiles listed on the right.*

## What It Does

- Opens a CSV file and parses each line into a tile (column letter, row, terrain type, value)
- **Validates each line** and skips the ones that are invalid, without stopping the load
- Shows a summary of how many tiles loaded and which lines were rejected, with the reason for each
- Draws the grid with one colour per terrain type
- Lists every loaded tile and can add up their values (**Sum Terrain**)

| Terrain | Colour |
|---|---|
| Ground | Sandy brown (also the default for any cell with no tile) |
| Mountain | Light grey |
| Forest | Green |
| Town | Purple |

## Running It

**Requirements:** Windows, Visual Studio 2019 or 2022 with the **.NET desktop development** workload (the project targets .NET Framework 4.8).

1. Open `PracticalTest3.sln` in Visual Studio
2. Press **F5** to build and run
3. Click **Open** and choose a map from the `sample-maps` folder

This is a classic .NET Framework project, so `dotnet run` is not supported.

## Troubleshooting

If Visual Studio reports `Couldn't process file Form1.resx ... mark of the web`, the project was downloaded as a ZIP. Right-click the ZIP, choose **Properties**, tick **Unblock**, click OK, then extract it again. Cloning with `git clone` avoids the problem.

## CSV Format

One tile per line: `Column,Row,Terrain,Value`

```
C,7,Mountain,100
G,32,Town,500
```

| Field | Rules |
|---|---|
| Column | A single letter, A to Z |
| Row | An integer, 1 to 50 |
| Terrain | `Ground`, `Mountain`, `Forest` or `Town` (not case-sensitive) |
| Value | An integer |

A line is rejected, with a message, if it has the wrong number of fields, a bad column, a row that is not an integer or is out of range, an unknown terrain, a value that is not an integer, or a cell that appears twice. All the valid lines still load.

## Sample Maps

| File | Purpose | Expected result |
|---|---|---|
| `SmallMap.csv` | Quick test | 8 tiles, no errors |
| `LargeMap.csv` | Full valid map | 97 tiles, no errors, sum 8500 |
| `BadMap.csv` | Deliberately broken data | 90 tiles loaded, 7 lines rejected, sum 7720 |

The 7 rejected lines in `BadMap.csv` show each kind of error: a missing column, missing fields, extra fields, a row that is not a number (`1T`) and a value that is not a number (`AA`).

![BadMap.csv loaded in the viewer](docs/reference-badmap.jpg)

*Reference output for `BadMap.csv`: tiles with bad data are missing from the map.*

## Project Structure

| File | Responsibility |
|---|---|
| `Tile.cs` | The `Tile` class and the `TerrainType` enum |
| `MapParser.cs` | Parses and validates map lines. No UI code, so it can be unit tested on its own |
| `MapRenderer.cs` | Draws a list of tiles onto a `Bitmap` |
| `Form1.cs` | The window: file dialog, buttons, list box and picture box |

The map is drawn into a `Bitmap` shown by the picture box, so it stays on screen when the window is resized, covered or minimised.

## Possible Improvements

- Unit tests for `MapParser`, using the three sample maps
- Show the rejected lines in a panel in the window, not only in a pop-up
- Make the grid size and colours configurable
- Export the rendered map as a PNG
