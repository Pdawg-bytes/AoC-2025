using System.Runtime.CompilerServices;

using static AoC_2025.InputSecrets;

namespace AoC_2025.Puzzles
{
    internal class Day04 : IPuzzle
    {
        public int PuzzleID => 4;

        private readonly (int dy, int dx)[] _directions =
        [
            (-1, -1), (-1, 0), (-1, 1),
            (0, -1),           (0, 1),
            (1, -1),  (1, 0),  (1, 1)
        ];

        private bool[][] _input;
        private int _rows;
        private int _cols;


        public string FindAnswer(byte part)
        {
            _input = [..Day4Input.Split("\r\n").Select(row => row.Select(c => c switch
            {
                '@' => true,
                '.' => false,
                _ => throw new InvalidOperationException($"Unexpected character: {c}")
            }).ToArray())];

            _rows = _input.Length;
            _cols = _input[0].Length;

            if (part == 1)
                return AccessibleRolls().Count().ToString();
            else
            {
                int removed = 0;
                var queue   = new Queue<(int y, int x)>(AccessibleRolls());

                while (queue.Count > 0)
                {
                    var (y, x) = queue.Dequeue();
                    if (!_input[y][x]) continue;

                    if (IsRollAccessible(y, x))
                    {
                        _input[y][x] = false;
                        removed++;

                        var action = new EnqueueAction { Queue = queue };
                        ForEachNeighbor(y, x, ref action);
                    }
                }

                return removed.ToString();
            }
        }


        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private IEnumerable<(int y, int x)> AccessibleRolls()
        {
            for (int y = 0; y < _rows; y++)
                for (int x = 0; x < _cols; x++)
                    if (_input[y][x] && IsRollAccessible(y, x))
                        yield return (y, x);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private bool IsRollAccessible(int y, int x)
        {
            var counter = new CountAction();
            ForEachNeighbor(y, x, ref counter);
            return counter.Count < 4;
        }


        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void ForEachNeighbor<T>(int y, int x, ref T action) where T : struct, INeighborAction
        {
            foreach (var (dy, dx) in _directions)
            {
                int ny = y + dy;
                int nx = x + dx;

                if ((uint)ny < (uint)_rows && (uint)nx < (uint)_cols && _input[ny][nx])
                    action.Invoke(ny, nx);
            }
        }

        private struct EnqueueAction : INeighborAction
        {
            public Queue<(int y, int x)> Queue;
            public void Invoke(int y, int x) => Queue.Enqueue((y, x));
        }

        private struct CountAction : INeighborAction
        {
            public int Count;
            public void Invoke(int y, int x) => Count++;
        }

        public interface INeighborAction
        {
            void Invoke(int y, int x);
        }
    }
}