using Microsoft.Z3;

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
                sum += part == 1 ? MinPresses(machine) : SolveMachine(machine);

            return sum.ToString();
        }


        private ulong MinPresses(Machine machine)
        {
            int target  = machine.Indicators;
            var buttons = machine.Buttons;

            HashSet<int> visited = [];
            Queue<(int state, ulong presses)> queue = [];

            queue.Enqueue((0, 0));
            visited.Add(0);

            while (queue.Count > 0)
            {
                var (state, presses) = queue.Dequeue();

                if (state == target)
                    return presses;

                foreach (int button in buttons)
                {
                    int next = state ^ button;

                    if (visited.Add(next))
                        queue.Enqueue((next, presses + 1));
                }
            }

            return ulong.MaxValue;
        }

        private ulong SolveMachine(Machine machine)
        {
            using Context ctx = new();
            Optimize solver = ctx.MkOptimize();

            IntExpr[] presses = machine.Buttons
                .Select((b, i) => (IntExpr)ctx.MkIntConst($"press_{i}"))
                .ToArray();

            foreach (var p in presses)
                solver.Add(ctx.MkGe(p, ctx.MkInt(0)));

            for (int j = 0; j < machine.Joltages.Count; j++)
            {
                ArithExpr sum = ctx.MkInt(0);
                for (int i = 0; i < machine.Buttons.Count; i++)
                {
                    if ((machine.Buttons[i] & (1 << j)) != 0)
                        sum = ctx.MkAdd(sum, presses[i]);
                }

                solver.Add(ctx.MkEq(sum, ctx.MkInt(machine.Joltages[j])));
            }

            ArithExpr totalPresses = ctx.MkAdd(presses);
            solver.MkMinimize(totalPresses);

            if (solver.Check() == Status.SATISFIABLE)
                return ulong.Parse(solver.Model.Evaluate(totalPresses).ToString());
            else
                return ulong.MaxValue;
        }



        private Machine ParseLine(string line)
        {
            Machine machine = new();

            string indicatorPart = line.Substring(line.IndexOf('['), line.IndexOf(']') - line.IndexOf('[') + 1);
            string joltagesPart  = line.Substring(line.IndexOf('{'), line.IndexOf('}') - line.IndexOf('{') + 1);
            string buttonsPart   = line.Substring(line.IndexOf(']') + 1, line.IndexOf('{') - line.IndexOf(']') - 1);

            int indMask  = 0;
            string chars = indicatorPart.Trim('[', ']');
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