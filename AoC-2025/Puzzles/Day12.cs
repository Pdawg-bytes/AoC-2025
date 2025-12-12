using static AoC_2025.InputSecrets;

namespace AoC_2025.Puzzles
{
    internal class Day12 : IPuzzle
    {
        public int PuzzleID => 12;

        public string FindAnswer(byte part)
        {
            var (shapes, regions) = Parse(Day12Input);
            int[] shapeAreas = [..shapes.Select(s => s.Area)];

            ulong fits = 0;

            foreach (var region in regions)
            {
                int regionArea = region.Width * region.Height;
                int neededArea = 0;

                for (int i = 0; i < region.ShapeCounts.Length; i++)
                    neededArea += region.ShapeCounts[i] * shapeAreas[i];

                if (neededArea <= regionArea)
                    fits++;
            }

            return fits.ToString();
        }


        private (List<Shape> shapes, List<Region> regions) Parse(string input)
        {
            List<Shape> shapes   = [];
            List<Region> regions = [];

            string[] lines = input.Split("\r\n", StringSplitOptions.RemoveEmptyEntries);
            int i = 0;

            while (i < lines.Length && !lines[i].Contains('x'))
            {
                var header = lines[i].Trim();
                int index  = int.Parse(header.TrimEnd(':'));
                i++;

                var gridLines = new List<string>();
                while (i < lines.Length && !string.IsNullOrWhiteSpace(lines[i]) && !lines[i].Contains(':'))
                {
                    gridLines.Add(lines[i]);
                    i++;
                }

                bool[][] grid = gridLines
                    .Select(line => line.Select(ch => ch == '#').ToArray())
                    .ToArray();

                int area = grid.Sum(row => row.Count(cell => cell));

                shapes.Add(new Shape { Index = index, Area = area, Grid = grid });
            }

            while (i < lines.Length)
            {
                var line = lines[i].Trim();
                if (string.IsNullOrWhiteSpace(line)) { i++; continue; }

                var parts  = line.Split(':');
                var dims   = parts[0].Split('x');
                int width  = int.Parse(dims[0]);
                int height = int.Parse(dims[1]);

                int[] counts = [..parts[1].Trim().Split(' ').Select(int.Parse)];

                regions.Add(new Region { Width = width, Height = height, ShapeCounts = counts });
                i++;
            }

            return (shapes, regions);
        }

        private readonly struct Shape
        {
            internal int Index { get; init; }
            internal int Area { get; init; }
            internal bool[][] Grid { get; init; }
        }

        private readonly struct Region
        {
            internal int Width { get; init; }
            internal int Height { get; init; }
            internal int[] ShapeCounts { get; init; }
        }
    }
}