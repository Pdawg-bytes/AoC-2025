using static AoC_2025.InputSecrets;

namespace AoC_2025.Puzzles
{
    internal class Day06 : IPuzzle
    {
        public int PuzzleID => 6;


        public string FindAnswer(byte part)
        {
            string[] lines = Day6Input.Split("\r\n");

            ReadOnlySpan<string> numStrings = lines[..^1].AsSpan();
            ReadOnlySpan<char> operators    = lines[^1];

            ulong sum = 0;

            ulong[] numbers   = new ulong[numStrings.Length];
            Span<char> numFmt = stackalloc char[numStrings.Length];

            for (int i = 0; i < operators.Length; i++)
            {
                char op = operators[i];
                if (op == ' ') continue;

                int end = FindEndIndex(operators, i, part != 1);

                if (part == 1)
                    ParsePart1(numStrings, i, end, numbers);
                else
                    ParsePart2(numStrings, i, end, numbers, numFmt);

                sum += (op == '+')
                    ? numbers.Aggregate(0UL, (a, b) => a + b)
                    : numbers.Where(value => value != 0).Aggregate(1UL, (a, b) => a * b);
            }

            return sum.ToString();
        }


        private int FindEndIndex(ReadOnlySpan<char> operators, int start, bool incrementFinal)
        {
            for (int i = start + 1; i < operators.Length; i++)
            {
                if (operators[i] is '+' or '*')
                    return i;
            }

            return operators.Length + (incrementFinal ? 1 : 0);
        }

        private int ParsePart1(ReadOnlySpan<string> numStrings, int start, int end, ulong[] buffer)
        {
            int count = numStrings.Length;

            for (int i = 0; i < count; i++)
                buffer[i] = ulong.Parse(numStrings[i].AsSpan()[start..end]);

            return count;
        }

        private int ParsePart2(ReadOnlySpan<string> numStrings, int start, int end, ulong[] buffer, Span<char> numFmt)
        {
            end--;
            int count = end - start;

            EnsureCapacity(ref buffer, count);
            Array.Clear(buffer);

            for (int i = 0; i < count; i++)
            {
                numFmt.Fill(' ');

                for (int j = 0; j < numStrings.Length; j++)
                    numFmt[j] = numStrings[j][start + i];

                buffer[i] = ulong.Parse(numFmt);
            }

            return count;
        }


        private void EnsureCapacity(ref ulong[] buffer, int needed)
        {
            if (buffer.Length < needed)
                Array.Resize(ref buffer, needed);
        }
    }
}