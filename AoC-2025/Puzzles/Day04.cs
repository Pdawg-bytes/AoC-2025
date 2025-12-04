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

        private bool[][] input;
        private int rows;
        private int cols;


        public string FindAnswer(byte part)
        {
            input = Day4Input.Split("\r\n").Select(row => row.Select(c => c switch
            {
                '@' => true,
                '.' => false,
                _ => throw new InvalidOperationException($"Unexpected character: {c}")
            }).ToArray()).ToArray();

            rows = input.Length;
            cols = input[0].Length;

            if (part == 1)
                return AccessibleCells().Count().ToString();
            else
            {
                int removed = 0;
                var queue   = new Queue<(int y, int x)>(AccessibleCells());

                while (queue.Count > 0)
                {
                    var (y, x) = queue.Dequeue();
                    if (!input[y][x]) continue;

                    if (IsRollAccessible(y, x))
                    {
                        input[y][x] = false;
                        removed++;

                        foreach (var (dy, dx) in directions)
                        {
                            int ny = y + dy, nx = x + dx;
                            if (ny >= 0 && ny < rows && nx >= 0 && nx < cols && input[ny][nx])
                                queue.Enqueue((ny, nx));
                        }
                    }
                }

                return removed.ToString();
            }
        }


        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private IEnumerable<(int y, int x)> AccessibleCells()
        {
            for (int y = 0; y < rows; y++)
                for (int x = 0; x < cols; x++)
                    if (input[y][x] && IsRollAccessible(y, x))
                        yield return (y, x);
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
                    if (input[ny][nx])
                        count++;
                }
            }

            return count < 4;
        }
    }
}