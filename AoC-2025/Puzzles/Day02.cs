using System.Runtime.CompilerServices;

using static AoC_2025.InputSecrets;

namespace AoC_2025.Puzzles
{
    internal class Day02 : IPuzzle
    {
        public int PuzzleID => 2;

        private static readonly ulong[] _pow10 =
        [
            1UL,
            10UL,
            100UL,
            1_000UL,
            10_000UL,
            100_000UL,
            1_000_000UL,
            10_000_000UL,
            100_000_000UL,
            1_000_000_000UL,
            10_000_000_000UL,
            100_000_000_000UL,
            1_000_000_000_000UL,
            10_000_000_000_000UL,
            100_000_000_000_000UL,
            1_000_000_000_000_000UL,
            10_000_000_000_000_000UL,
            100_000_000_000_000_000UL,
            1_000_000_000_000_000_000UL
        ];


        public string FindAnswer(byte part)
        {
            string[] ranges = Day2Input.Split(',');
            HashSet<ulong> invalid = [];
            ulong sum = 0;

            foreach (ReadOnlySpan<char> range in ranges)
            {
                int split   = range.IndexOf('-');
                ulong start = ulong.Parse(range[..split]);
                ulong end   = ulong.Parse(range[(split + 1)..]);

                for (ulong id = start; id <= end; id++)
                {
                    if (CheckID(id, part == 1) && invalid.Add(id))
                        sum += id;
                }
            }

            return sum.ToString();
        }

        private bool CheckID(ulong id, bool part1)
        {
            int digits = (int)Math.Log10(id) + 1;
            if (part1 && (digits & 1) != 0) return false;

            int halfDigits = digits >> 1;

            for (int len = 1; len <= halfDigits; len++)
            {
                if ((part1 && len != halfDigits) || (digits % len != 0))
                    continue;

                ulong chunk = id     / _pow10[digits - len];
                int repeats = digits / len;

                if (Repeat(chunk, len, repeats) == id) return true;
            }

            return false;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private ulong Repeat(ulong chunk, int len, int repeats)
        {
            ulong result = 0;

            for (int i = 0; i < repeats; i++)
                result = result * _pow10[len] + chunk;

            return result;
        }
    }
}