using System.Collections.Generic;
using System.Drawing;

namespace PracticalTest3
{
    /// <summary>Draws a map onto a Bitmap. Drawing into a Bitmap means the picture survives the window being resized, covered or minimised.</summary>
    public static class MapRenderer
    {
        public const int TileSize = 10;

        private static readonly Dictionary<TerrainType, Color> Colors = new Dictionary<TerrainType, Color>
        {
            { TerrainType.Ground,   Color.SandyBrown },
            { TerrainType.Mountain, Color.LightGray },
            { TerrainType.Forest,   Color.ForestGreen },
            { TerrainType.Town,     Color.Purple }
        };

        public static Bitmap Render(IEnumerable<Tile> tiles)
        {
            // Every cell starts as ground; the loaded tiles are laid over the top.
            var grid = new TerrainType[MapParser.NumColumns, MapParser.NumRows];
            foreach (Tile tile in tiles)
                grid[tile.Column - 1, tile.Row - 1] = tile.Terrain;

            int width = MapParser.NumColumns * TileSize + 1;
            int height = MapParser.NumRows * TileSize + 1;
            var bitmap = new Bitmap(width, height);

            var brushes = new Dictionary<TerrainType, SolidBrush>();
            foreach (KeyValuePair<TerrainType, Color> entry in Colors)
                brushes[entry.Key] = new SolidBrush(entry.Value);

            try
            {
                using (Graphics paper = Graphics.FromImage(bitmap))
                using (var gridPen = new Pen(Color.Gray, 1))
                {
                    paper.Clear(Color.White);

                    for (int col = 0; col < MapParser.NumColumns; col++)
                    {
                        for (int row = 0; row < MapParser.NumRows; row++)
                        {
                            int x = col * TileSize;
                            int y = row * TileSize;
                            paper.FillRectangle(brushes[grid[col, row]], x, y, TileSize, TileSize);
                            paper.DrawRectangle(gridPen, x, y, TileSize, TileSize);
                        }
                    }
                }
            }
            finally
            {
                foreach (SolidBrush brush in brushes.Values)
                    brush.Dispose();
            }

            return bitmap;
        }
    }
}
