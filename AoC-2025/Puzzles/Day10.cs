using static AoC_2025.InputSecrets;

namespace AoC_2025.Puzzles
{
    internal class Day10 : IPuzzle
    {
        public int PuzzleID => 10;

        public string FindAnswer(byte part)
        {
            string[] lines         = Day10Input.Split("\r\n");
            List<Machine> machines = new(lines.Length);

            foreach (var line in lines)
                machines.Add(ParseLine(line));

            ulong sum = 0;
            foreach (var machine in machines)
                sum += MinPresses(machine);

            return sum.ToString();
        }


        private ulong MinPresses(Machine machine)
        {
            int target  = machine.Indicators;
            var buttons = machine.Buttons;

            var visited = new HashSet<int>();
            var queue   = new Queue<(int state, ulong presses)>();

            queue.Enqueue((0, 0));
            visited.Add(0);

            while (queue.Count > 0)
            {
                var (state, presses) = queue.Dequeue();

                if (state == target)
                    return presses;

                foreach (var button in buttons)
                {
                    int next = state ^ button;

                    if (visited.Add(next))
                        queue.Enqueue((next, presses + 1));
                }
            }

            return ulong.MaxValue;
        }


        private Machine ParseLine(string line)
        {
            var machine = new Machine();

            var indicatorPart = line.Substring(line.IndexOf('['), line.IndexOf(']') - line.IndexOf('[') + 1);
            var joltagesPart  = line.Substring(line.IndexOf('{'), line.IndexOf('}') - line.IndexOf('{') + 1);
            var buttonsPart   = line.Substring(line.IndexOf(']') + 1, line.IndexOf('{') - line.IndexOf(']') - 1);

            int indMask = 0;
            var chars   = indicatorPart.Trim('[', ']');
            for (int i = 0; i < chars.Length; i++)
            {
                if (chars[i] == '#')
                    indMask |= (1 << i);
            }
            machine.Indicators = indMask;

            machine.Buttons = [];
            foreach (var group in buttonsPart.Split(' ', StringSplitOptions.RemoveEmptyEntries))
            {
                int mask = 0;
                foreach (var n in group.Trim('(', ')')
                                       .Split(',', StringSplitOptions.RemoveEmptyEntries)
                                       .Select(int.Parse))
                {
                    mask |= (1 << n);
                }

                machine.Buttons.Add(mask);
            }

            machine.Joltages = joltagesPart.Trim('{', '}')
                                           .Split(',', StringSplitOptions.RemoveEmptyEntries)
                                           .Select(int.Parse)
                                           .ToList();

            return machine;
        }

        private struct Machine
        {
            internal int Indicators;
            internal List<int> Buttons;
            internal List<int> Joltages;
        }
    }
}