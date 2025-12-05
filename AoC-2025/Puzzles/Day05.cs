using static AoC_2025.InputSecrets;

using Range = (ulong start, ulong end);

namespace AoC_2025.Puzzles
{
    internal class Day05 : IPuzzle
    {
        public int PuzzleID => 5;


        public string FindAnswer(byte part)
        {
            string[] split = Day5Input.Split("\r\n\r\n");

            var ranges = split[0].Split("\r\n", StringSplitOptions.RemoveEmptyEntries)
            .Select(range =>
            {
                int dashIndex = range.IndexOf('-');
                ulong start   = ulong.Parse(range[..dashIndex]);
                ulong end     = ulong.Parse(range[(dashIndex + 1)..]);
                return (start, end);
            }).ToArray().OrderBy(r => r.start);

            ulong[] ingredients = [..split[1].Split("\r\n").Select(ulong.Parse)];

            return part switch
            {
                1 => CountAvailableFresh(ingredients, ranges).ToString(),
                2 => CountAllFresh(ranges).ToString(),
                _ => "Invalid part"
            };
        }

        private ulong CountAvailableFresh(ulong[] ingredients, IEnumerable<Range> ranges)
        {
            ulong fresh = 0;

            foreach (ulong ingredient in ingredients)
            {
                foreach (var (start, end) in ranges)
                {
                    if (ingredient >= start && ingredient <= end)
                    {
                        fresh++;
                        break;
                    }
                }
            }

            return fresh;
        }

        private ulong CountAllFresh(IEnumerable<Range> ranges)
        {
            ulong fresh = 0;

            List<(ulong start, ulong end)> merged = [];

            foreach (var r in ranges)
            {
                if (merged.Count == 0)
                {
                    merged.Add(r);
                    continue;
                }

                var last = merged[^1];

                if (r.start > last.end + 1)
                    merged.Add(r);
                else
                    merged[^1] = (last.start, Math.Max(last.end, r.end));
            }

            foreach (var (start, end) in merged)
                fresh += (end - start + 1);

            return fresh;
        }
    }
}