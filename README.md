Terrain Simulation – Elevation & Map Visualizer

This project demonstrates data-driven terrain simulation and visualization using C#.
It reads terrain data from CSV files, processes height values, and produces a graphical
map that can be compared to real-world reference images.

-----------------------------------------------------------------------
Getting Started
-----------------------------------------------------------------------
1. Download and Extract
   - Download the ZIP file: terrain exercise.zip
   - Extract it anywhere on your computer.

   Inside the extracted folder, you will find:
       /TerrainSimulation
       ├── TerrainSimulation.sln
       ├── Program.cs
       ├── Terrain.cs
       ├── MapRenderer.cs
       ├── LargeMap.csv
       ├── BadMap.csv
       ├── reference_LargeMap.jpeg
       ├── reference_BadMap.jpeg
       └── README.txt

-----------------------------------------------------------------------
Running the Simulation
-----------------------------------------------------------------------
Option 1 – Visual Studio
1. Open Visual Studio  
2. Go to: File → Open → Project/Solution  
3. Open: TerrainSimulation.sln  
4. Build & run the project (Ctrl + F5)

Option 2 – Command Line (.NET SDK required)
   cd "TerrainSimulation"
   dotnet run

-----------------------------------------------------------------------
Loading a Map
-----------------------------------------------------------------------
When the program starts:
1. Select: File → Open  
2. Choose one of the following files:
   - LargeMap.csv  → Correct dataset with smooth elevation
   - BadMap.csv    → Contains intentionally broken values for validation testing

The program validates the CSV, visualizes the elevation grid, and color-codes tiles
based on height.

-----------------------------------------------------------------------
Features
-----------------------------------------------------------------------
- Dynamic CSV loading of terrain datasets
- Graceful handling of invalid or missing data
- Interpolation used to repair broken entries
- Elevation mapped to color gradients for visualization
- Side-by-side verification with included JPEG reference maps
- Uses inheritance + method overriding for clean, reusable class design

-----------------------------------------------------------------------
Verifying Results
-----------------------------------------------------------------------
After loading a map:
Compare the program’s visual output to the included reference images:

CSV File        Reference Image               Description
-------------------------------------------------------------------
LargeMap.csv    reference_LargeMap.jpeg       Smooth & accurate map
BadMap.csv      reference_BadMap.jpeg         Demonstrates error detection

-----------------------------------------------------------------------
Technical Notes
-----------------------------------------------------------------------
- Written in C# (.NET 6 / Framework 4.8 compatible)
- Works on Visual Studio 2019 or 2022
- Uses System.Drawing for graphics and rendering

-----------------------------------------------------------------------
Portfolio Summary
-----------------------------------------------------------------------
Terrain Simulation (C#): Created a modular terrain visualization tool that loads
CSV elevation datasets, validates and corrects errors, and produces color-coded
map output for comparison against reference images. Implemented inheritance and
method overriding to support clean object-oriented structure.
