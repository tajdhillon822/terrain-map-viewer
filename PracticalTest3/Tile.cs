namespace PracticalTest3
{
    /// <summary>The kinds of terrain a map tile can have.</summary>
    public enum TerrainType
    {
        Ground,
        Mountain,
        Forest,
        Town
    }

    /// <summary>One validated map tile: where it is, what it is, and its numeric value.</summary>
    public class Tile
    {
        /// <summary>Column number, 1..26 (A..Z).</summary>
        public int Column { get; }

        /// <summary>Row number, 1..50.</summary>
        public int Row { get; }

        public TerrainType Terrain { get; }

        public int Value { get; }

        public Tile(int column, int row, TerrainType terrain, int value)
        {
            Column = column;
            Row = row;
            Terrain = terrain;
            Value = value;
        }

        /// <summary>Column as a letter, A..Z.</summary>
        public string ColumnLetter
        {
            get { return ((char)('A' + Column - 1)).ToString(); }
        }
    }
}
