using static AoC_2025.InputSecrets;

namespace AoC_2025.Puzzles
{
    internal class Day01 : IPuzzle
    {
        public int PuzzleID => 1;


        private int dialPosition = 50;
        private int rotations = 0;

        private const int Range = 100;

        public int DialPosition
        {
            get => dialPosition;
            set
            {
                int old      = dialPosition;
                int delta    = value - old;
                int absDelta = Math.Abs(delta);

                int fullWraps = absDelta / Range;
                int rem       = absDelta % Range;
                int extra     = 0;

                if (rem > 0)
                {
                    if (delta > 0)
                    {
                        int need = (old == 0) ? Range : (Range - old);
                        if (rem >= need) extra = 1;
                    }
                    else if (delta < 0)
                    {
                        int need = (old == 0) ? Range : old;
                        if (rem >= need) extra = 1;
                    }
                }

                rotations = fullWraps + extra;
                dialPosition = ((value % Range) + Range) % Range;
            }
        }

        public string FindAnswer(byte part)
        {
            int password = 0;

            ReadOnlySpan<char> textSpan = Day1Input.AsSpan();
            foreach (var lineSpan in textSpan.EnumerateLines())
            {
                int moveBy = int.Parse(lineSpan[1..]);

                DialPosition += lineSpan[0] switch
                {
                    'L' => -moveBy,
                    'R' =>  moveBy,
                    _   => -1
                };

                if (part == 1)
                {
                    if (DialPosition == 0) 
                        password++;
                }
                else
                    password += rotations;
            }

            return password.ToString();
        }
    }
}