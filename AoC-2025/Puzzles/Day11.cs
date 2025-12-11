using static AoC_2025.InputSecrets;

namespace AoC_2025.Puzzles
{
    internal class Day11 : IPuzzle
    {
        public int PuzzleID => 11;

        private Dictionary<string, string[]> _connections;
        private Dictionary<(string, bool, bool), ulong> _memo = [];

        public string FindAnswer(byte part)
        {
            _connections =
                Day11Input.Split("\r\n")
                .Select(line => (line[0..3], line[5..].Split(' '))).ToDictionary();

            return (part == 1 ?
                CountPaths("you", true, true) :
                CountPaths("svr", false, false)).ToString();
        }

        private ulong CountPaths(string node, bool seenDAC, bool seenFFT)
        {
            if (node == "out")
                return (seenDAC && seenFFT) ? 1UL : 0;

            var key = (node, seenDAC, seenFFT);
            if (_memo.TryGetValue(key, out ulong cached))
                return cached;

            ulong total = 0;

            if (_connections.TryGetValue(node, out string[]? value))
            {
                foreach (var child in value)
                {
                    bool nextSeenDAC = seenDAC || (child == "dac");
                    bool nextSeenFFT = seenFFT || (child == "fft");
                    total += CountPaths(child, nextSeenDAC, nextSeenFFT);
                }
            }

            _memo[key] = total;
            return total;
        }
    }
}