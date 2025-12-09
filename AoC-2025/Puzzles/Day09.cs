using static AoC_2025.InputSecrets;

namespace AoC_2025.Puzzles
{
    internal class Day09 : IPuzzle
    {
        public int PuzzleID => 9;


        public string FindAnswer(byte part)
        {
            (int x, int y)[] tiles = [..Day9Input.Split("\r\n").Select(line =>
            {
                int comma = line.IndexOf(',');
                return (int.Parse(line[0..comma]), int.Parse(line[(comma + 1)..]));
            })];

            ulong maxArea = 0;
            for (int i = 0; i < tiles.Length; i++)
            {
                for (int j = i + 1; j < tiles.Length; j++)
                {
                    var p1 = tiles[i];
                    var p2 = tiles[j];

                    long width  = Math.Abs(p2.x - p1.x) + 1;
                    long height = Math.Abs(p2.y - p1.y) + 1;
                    ulong area  = (ulong)(width * height);

                    if (area > maxArea)
                        maxArea = area;
                }
            }

            return maxArea.ToString();
        }
    }
}