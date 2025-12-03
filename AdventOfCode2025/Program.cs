using AdventOfCode2025.Days;

namespace AdventOfCode2025
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var result = Runner(3, 2).GetAwaiter().GetResult();
            Console.WriteLine(result);
        }


        static async Task<string> Runner(int day, int part)
        {
            //string input = await Util.ReadFromSite(day);
            //string input = await Util.ReadFromFile(day);
            string input = await Util.ReadExampleFromFile(day, part);

            return (day, part) switch
            {
                (1, 1) => await Day01.Part1(input),
                (1, 2) => await Day01.Part2(input),
                (2, 1) => await Day02.Part1(input),
                (2, 2) => await Day02.Part2(input),
                (3, 1) => await Day03.Part1(input),
                (3, 2) => await Day03.Part2(input),
                _ => "Not implemented yet!",
            };
        }
    }
}
