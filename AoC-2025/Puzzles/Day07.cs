using static AoC_2025.InputSecrets;

namespace AoC_2025.Puzzles
{
    internal class Day07 : IPuzzle
    {
        public int PuzzleID => 7;


        public string FindAnswer(byte part)
        {
            char[][] input = [..Day7Input.Split("\r\n")
                                         .Where((line, index) => index % 2 == 0)
                                         .Select(s => s.ToCharArray())];

            int width = input[0].Length;
            int start = width / 2;

            ulong[] counts = new ulong[width];
            ulong[] next   = new ulong[width];

            counts[start - 1] = 1;
            counts[start + 1] = 1;

            ulong part1 = 1;
            ulong part2 = 2;

            for (int i = 2; i < input.Length; i++)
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

                        part1++;
                        part2 += active;
                    }
                    else
                        next[j] += active;
                }

                (counts, next) = (next, counts);
            }

            return (part == 1) ? part1.ToString() : part2.ToString();
        }
    }
}