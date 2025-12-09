using System.Numerics;
using System.Runtime.CompilerServices;

using static AoC_2025.InputSecrets;

using Segment = (System.Numerics.Vector2 A, System.Numerics.Vector2 B);

namespace AoC_2025.Puzzles
{
    internal class Day09 : IPuzzle
    {
        public int PuzzleID => 9;

        public string FindAnswer(byte part)
        {
            string[] input      = Day9Input.Split("\r\n");
            List<Vector2> tiles = new(input.Length);

            foreach (ReadOnlySpan<char> line in input)
            {
                int comma = line.IndexOf(',');
                tiles.Add(new(int.Parse(line[0..comma]), int.Parse(line[(comma + 1)..])));
            }

            List<Segment> segments = new(tiles.Count);
            if (part != 1)
            {
                for (int i = 0; i < tiles.Count - 1; i++)
                    segments.Add((tiles[i], tiles[i + 1]));

                segments.Add((tiles[^1], tiles[0]));
            }

            ulong maxArea = 0;
            for (int i = 0; i < tiles.Count; i++)
            {
                for (int j = i + 1; j < tiles.Count; j++)
                {
                    Vector2 maxCorner = Vector2.Max(tiles[i], tiles[j]);
                    Vector2 minCorner = Vector2.Min(tiles[i], tiles[j]);

                    bool skip = false;
                    foreach (Segment seg in segments)
                    {
                        if (AABB(minCorner, maxCorner, seg))
                        {
                            skip = true;
                            break;
                        }
                    }
                    if (skip) continue;

                    Vector2 rect = (maxCorner - minCorner) + Vector2.One;
                    ulong area   = (ulong)rect.X * (ulong)rect.Y;

                    if (area > maxArea)
                        maxArea = area;
                }
            }

            return maxArea.ToString();
        }


        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private bool AABB(Vector2 rectMin, Vector2 rectMax, Segment seg)
        {
            Vector2 segMax = Vector2.Max(seg.A, seg.B);
            Vector2 segMin = Vector2.Min(seg.A, seg.B);

            return rectMin.X < segMax.X && rectMax.X > segMin.X &&
                   rectMin.Y < segMax.Y && rectMax.Y > segMin.Y;
        }
    }
}