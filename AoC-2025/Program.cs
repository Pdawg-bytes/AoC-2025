using AoC_2025.Puzzles;

namespace AoC_2025
{
    internal class Program
    {
        static void Main(string[] args)
        {
            IPuzzle[] puzzles =
            {
                new Day01(),
                new Day02(),
                new Day03(),
                new Day04(),
                new Day05(),
                new Day06(),
                new Day07(),
                new Day08(),
                new Day09(),
                new Day10(),
                new Day11(),
                new Day12()
            };

            Console.WriteLine("Welcome to Pdawg's AoC 2025!");
            Console.WriteLine("Enter the puzzle ID to solve (1 - 12): ");

            if (!int.TryParse(Console.ReadLine(), out int puzzleId))
                throw new FormatException("Unable to parse puzzle ID.");

            if (puzzleId <= 0 || puzzleId > 12) throw new ArgumentOutOfRangeException("The puzzle ID cannot be <= 0 or > 12.");
            if (puzzleId > puzzles.Length) throw new NotImplementedException("This puzzle has not been implemented yet.");

            Console.WriteLine("Enter the part to solve.");
            if (!byte.TryParse(Console.ReadLine(), out byte part))
                throw new FormatException("Unable to parse puzzle part.");

            if (part <= 0 && part > 2) throw new ArgumentOutOfRangeException("The part cannot be 0. Must be >= 1.");

            Console.WriteLine($"Answer to puzzle {puzzleId}, part {part}: {puzzles[puzzleId - 1].FindAnswer(part)}");
        }
    }
}