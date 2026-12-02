using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace PracticalTest3
{
    public partial class Form1 : Form
    {
        // Tiles from the most recently loaded file (valid lines only).
        private readonly List<Tile> tiles = new List<Tile>();

        public Form1()
        {
            InitializeComponent();
        }

        // =========================
        // ===== File Loading  =====
        // =========================

        private void buttonOpenFile_Click(object sender, EventArgs e)
        {
            string path;

            using (var dlg = new OpenFileDialog
            {
                Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*",
                Title = "Open Map File"
            })
            {
                if (dlg.ShowDialog() != DialogResult.OK)
                    return;

                path = dlg.FileName;
            }

            LoadMap(path);
        }

        private void LoadMap(string path)
        {
            ResetData();

            ParseResult result;
            try
            {
                result = MapParser.Parse(File.ReadAllLines(path));
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                MessageBox.Show("Error reading file: " + ex.Message, "I/O Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            tiles.AddRange(result.Tiles);

            listBoxData.BeginUpdate();
            foreach (Tile tile in tiles)
                listBoxData.Items.Add(FormatRow(tile));
            listBoxData.EndUpdate();

            DisplayMap();
            ShowLoadSummary(result);
        }

        private void ShowLoadSummary(ParseResult result)
        {
            if (result.Errors.Count == 0)
            {
                MessageBox.Show(
                    $"Loaded {tiles.Count} tile(s) with no errors.",
                    "Map Loaded",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            string preview = string.Join(Environment.NewLine, result.Errors.Take(15));
            if (result.Errors.Count > 15)
                preview += Environment.NewLine + $"... (+{result.Errors.Count - 15} more)";

            MessageBox.Show(
                $"Loaded {tiles.Count} tile(s). {result.Errors.Count} line(s) were skipped:" +
                $"{Environment.NewLine}{Environment.NewLine}{preview}",
                "Map Load Warnings",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }

        private static string FormatRow(Tile tile)
        {
            return tile.ColumnLetter.PadRight(10) +
                   tile.Row.ToString().PadRight(10) +
                   tile.Terrain.ToString().PadRight(12) +
                   tile.Value.ToString().PadLeft(8);
        }

        // =========================
        // ===== Drawing Map   =====
        // =========================

        private void DisplayMap()
        {
            ClearMapImage();
            pictureBoxMap.Image = MapRenderer.Render(tiles);
        }

        private void ClearMapImage()
        {
            Image old = pictureBoxMap.Image;
            pictureBoxMap.Image = null;
            if (old != null)
                old.Dispose();
        }

        // =========================
        // ===== UI / Buttons  =====
        // =========================

        private void buttonSumTerrain_Click(object sender, EventArgs e)
        {
            long totalValue = tiles.Sum(t => (long)t.Value);
            MessageBox.Show("Total value of all tiles: " + totalValue,
                "Sum of Values", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void buttonClear_Click(object sender, EventArgs e)
        {
            ResetData();
        }

        private void buttonExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        // =========================
        // ===== Utilities     =====
        // =========================

        private void ResetData()
        {
            tiles.Clear();
            listBoxData.Items.Clear();
            ClearMapImage();
        }
    }
}
