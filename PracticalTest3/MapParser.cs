using System;
using System.Collections.Generic;
using System.Globalization;

namespace PracticalTest3
{
    /// <summary>The outcome of parsing a map file: the valid tiles and a message for each rejected line.</summary>
    public class ParseResult
    {
        public List<Tile> Tiles { get; } = new List<Tile>();
        public List<string> Errors { get; } = new List<string>();
    }

    /// <summary>
    /// Reads map lines in the form "Column,Row,Terrain,Value" (for example "C,7,Mountain,100").
    /// Contains no UI code, so it can be unit tested on its own.
    /// </summary>
    public static class MapParser
    {
        public const int NumColumns = 26; // A..Z
        public const int NumRows = 50;    // 1..50

        public static ParseResult Parse(IEnumerable<string> lines)
        {
            if (lines == null)
                throw new ArgumentNullException(nameof(lines));

            var result = new ParseResult();
            var seen = new HashSet<string>();
            int lineNo = 0;

            foreach (string line in lines)
            {
                lineNo++;
                if (string.IsNullOrWhiteSpace(line))
                    continue;

                string[] parts = line.Split(',');
                if (parts.Length != 4)
                {
                    result.Errors.Add($"Line {lineNo}: Expected 4 fields, got {parts.Length}. Raw: {line}");
                    continue;
                }

                if (!TryParseColumn(parts[0], out int column, out string error))
                {
                    result.Errors.Add($"Line {lineNo}: {error}");
                    continue;
                }

                if (!TryParseRow(parts[1], out int row, out error))
                {
                    result.Errors.Add($"Line {lineNo}: {error}");
                    continue;
                }

                if (!TryParseTerrain(parts[2], out TerrainType terrain, out error))
                {
                    result.Errors.Add($"Line {lineNo}: {error}");
                    continue;
                }

                if (!TryParseInt(parts[3], "value", out int value, out error))
                {
                    result.Errors.Add($"Line {lineNo}: {error}");
                    continue;
                }

                // The same cell must not appear twice.
                if (!seen.Add(column + "," + row))
                {
                    result.Errors.Add($"Line {lineNo}: Duplicate tile at column {column}, row {row}. Ignored.");
                    continue;
                }

                result.Tiles.Add(new Tile(column, row, terrain, value));
            }

            return result;
        }

        private static bool TryParseColumn(string s, out int column, out string error)
        {
            column = 0;
            error = null;

            string text = (s ?? "").Trim().ToUpperInvariant();
            if (text.Length == 0)
            {
                error = "Missing column letter.";
                return false;
            }

            if (text.Length != 1 || text[0] < 'A' || text[0] > 'Z')
            {
                error = $"Invalid column '{text}'. Expected A..Z.";
                return false;
            }

            column = text[0] - 'A' + 1; // 1..26
            return true;
        }

        private static bool TryParseRow(string s, out int row, out string error)
        {
            error = null;

            if (!int.TryParse((s ?? "").Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out row))
            {
                error = $"Invalid row '{s}'. Must be an integer.";
                return false;
            }

            if (row < 1 || row > NumRows)
            {
                error = $"Row '{row}' out of bounds (1..{NumRows}).";
                return false;
            }

            return true;
        }

        private static bool TryParseTerrain(string s, out TerrainType terrain, out string error)
        {
            error = null;
            string text = (s ?? "").Trim();

            // Enum.TryParse would also accept numbers such as "1", so require a name that starts with a letter.
            if (text.Length == 0 ||
                !char.IsLetter(text[0]) ||
                !Enum.TryParse(text, true, out terrain) ||
                !Enum.IsDefined(typeof(TerrainType), terrain))
            {
                terrain = TerrainType.Ground;
                error = $"Unknown terrain '{text}'. Expected Ground/Mountain/Forest/Town.";
                return false;
            }

            return true;
        }

        private static bool TryParseInt(string s, string label, out int value, out string error)
        {
            error = null;

            if (!int.TryParse((s ?? "").Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out value))
            {
                error = $"Invalid {label} '{s}'. Must be an integer.";
                return false;
            }

            return true;
        }
    }
}
