using System.Runtime.CompilerServices;

using static AoC_2025.InputSecrets;

namespace AoC_2025.Puzzles
{
    internal class Day04 : IPuzzle
    {
        public int PuzzleID => 4;

        private readonly (int dy, int dx)[] directions =
        [
            (-1, -1), (-1, 0), (-1, 1),
            (0, -1),           (0, 1),
            (1, -1),  (1, 0),  (1, 1)
        ];

        private char[][] input;
        private int rows;
        private int cols;


        public string FindAnswer(byte part)
        {
            input = [..Day4Input.Split("\r\n").Select(row => row.ToCharArray())];
            rows  = input.Length;
            cols  = input[0].Length;

            if (part == 1)
            {
                int accessible = 0;
                Iterate((_, _) => accessible++);
                return accessible.ToString();
            }
            else
            {
                int removed = 0;
                bool changed;

                do
                {
                    changed = false;

                    Iterate((y, x) =>
                    {
                        input[y][x] = '.';
                        removed++;
                        changed = true;
                    });
                } while (changed);

                return removed.ToString();
            }
        }


        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void Iterate(Action<int, int> action)
        {
            for (int y = 0; y < rows; y++)
            {
                for (int x = 0; x < cols; x++)
                {
                    if (input[y][x] != '@') continue;
                    if (IsRollAccessible(y, x))
                        action(y, x);
                }
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private bool IsRollAccessible(int y, int x)
        {
            int count = 0;

            foreach (var (dy, dx) in directions)
            {
                int ny = y + dy;
                int nx = x + dx;

                if (ny >= 0 && ny < rows && nx >= 0 && nx < cols)
                {
                    if (input[ny][nx] == '@')
                        count++;
                }
            }

            return count < 4;
        }
    }
}