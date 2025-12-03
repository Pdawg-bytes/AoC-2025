using static AoC_2025.InputSecrets;

namespace AoC_2025.Puzzles
{
    internal class Day03 : IPuzzle
    {
        public int PuzzleID => 3;


        public string FindAnswer(byte part)
        {
            string[] packs = Day3Input.Split("\r\n");
            ulong sum      = 0;
            int size       = (part == 1) ? 2 : 12;

            foreach (ReadOnlySpan<char> pack in packs)
            {
                ulong joltage = 0;
                int start     = 0;

                for (int i = 0; i < size; i++)
                {
                    int maxIndex = pack.Length - (size - i);
                    int top      = 0;

                    for (int j = start; j <= maxIndex; j++)
                    {
                        int digit = pack[j] & 0x0F;
                        if (digit > top)
                        {
                            top   = digit;
                            start = j + 1;
                            if (digit == 9) break;
                        }
                    }

                    joltage = joltage * 10 + (ulong)top;
                }

                sum += joltage;
            }

            return sum.ToString();
        }
    }
}