using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace AdventOfCode2025.Days
{
    internal class Day03
    {
        public static async Task<string> Part1(string input)
        {
            string[] lines = input.Split("\r\n", StringSplitOptions.RemoveEmptyEntries);


            long sum = 0;
            foreach (string line in lines)
            {
                char tens = line[..^1].Max();
                int tensFirstIndex = line.IndexOf(tens);

                char ones = line[(tensFirstIndex + 1)..].Max();

                sum += long.Parse($"{tens}{ones}");
            }

            return sum.ToString();
        }

        public static async Task<string> Part2(string input)
        {
            string[] lines = input.Split("\r\n", StringSplitOptions.RemoveEmptyEntries);

            long sum = 0;
            foreach (string line in lines)
            {
                char[] placeValues = new char[12];

                string number = "";

                int startIndex = 0;
                int indexFromEnd = 11;

                while (true)
                {
                    char value = line[startIndex..^indexFromEnd].Max();
                    startIndex = line[startIndex..^indexFromEnd].IndexOf(value) + startIndex + 1;
                    indexFromEnd--;

                    number += value;

                    if (indexFromEnd == -1)
                        break;
                }

                Console.WriteLine(number);

                sum += long.Parse(number);
            }

            return sum.ToString();
        }
    }
}
