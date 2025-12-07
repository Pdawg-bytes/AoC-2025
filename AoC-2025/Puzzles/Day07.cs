using static AoC_2025.InputSecrets;

namespace AoC_2025.Puzzles
{
    internal class Day07 : IPuzzle
    {
        public int PuzzleID => 7;


        public string FindAnswer(byte part)
        {
            char[][] input = [..Day7Input.Split("\r\n").Select(s => s.ToCharArray())];
            int width      = input[0].Length;
            int start      = width / 2;

            return part == 1
                ? RunPart1(input, start, width).ToString()
                : RunPart2(input, start, width).ToString();
        }


        private uint RunPart1(char[][] input, int start, int width)
        {
            uint splits        = 1;
            HashSet<int> beams = new(width) { start - 1, start + 1 };

            for (int i = 4; i < input.Length; i += 2)
            {
                ReadOnlySpan<char> line = input[i];

                for (int j = 0; j < line.Length; j++)
                {
                    if (line[j] != '^' || !beams.Contains(j)) continue;

                    beams.Remove(j);
                    beams.Add(j - 1);
                    beams.Add(j + 1);
                    splits++;
                }
            }

            return splits;
        }

        private ulong RunPart2(char[][] input, int start, int width)
        {
            ulong[] counts = new ulong[width];
            ulong[] next   = new ulong[width];

            counts[start - 1] = 1;
            counts[start + 1] = 1;

            for (int i = 4; i < input.Length; i += 2)
            {
                Array.Clear(next);
                ReadOnlySpan<char> line = input[i];

                for (int j = 0; j < width; j++)
                {
                    ulong active = counts[j];
                    if (active == 0) continue;

                    if (line[j] == '^')
                    {
                        next[j - 1] += active;
                        next[j + 1] += active;
                    }
                    else
                        next[j] += active;
                }

                (counts, next) = (next, counts);
            }

            return counts.Aggregate(0UL, (a, b) => a + b);
        }
    }
}