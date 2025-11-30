using AdventOfCode2025.Days;

namespace AdventOfCode2025
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var result = Runner(1, 1).GetAwaiter().GetResult();
            Console.WriteLine(result);
        }



        static async Task<string> Runner(int day, int part)
        {
            //string input = await Util.ReadFromSite(day);
            string input = await Util.ReadFromFile(day);
            //string input = await Util.ReadExampleFromFile(day, part);
            //string input = await Util.ReadFromSite(day);

            switch (day, part)
            {
                case (1, 1): return await Day01.Part1(input);
                case (1, 2): return await Day01.Part1(input);
                default:
                    Console.WriteLine("Not implemented yet!");
                    break;
            }

            return await Day01.Part2();
        }
    }
}
