using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace AdventOfCode2025.Days
{
    internal class Day01
    {
        public static async Task<string> Part1(string input)
        {
            string[] lines = input.Split("\r\n", StringSplitOptions.RemoveEmptyEntries);

            var numbers = lines
                                  .Select(x =>
                                  {
                                      string s =
                                          x.StartsWith("L") ? "-" + x[1..] :
                                          x.StartsWith("R") ? x[1..] :
                                          x;

                                      return int.TryParse(s, out int num) ? num : 0;
                                  })
                                  .ToArray();

            int position = 50;
            int hits50 = 0;

            foreach (var number in numbers)
            {
                position += number % 100;

                if (position < 0 || position > 100)
                {
                    if (position < 0)
                        position = 100 + position;
                    else
                        position = position - 100;
                }

                if (position == 0 || position == 100)
                    hits50++;
            }

            return hits50.ToString();
        }

        public static async Task<string> Part2(string input)
        {
            string[] lines = input.Split("\r\n", StringSplitOptions.RemoveEmptyEntries);

            var numbers = lines
                                  .Select(x =>
                                  {
                                      string s =
                                          x.StartsWith("L") ? "-" + x[1..] :
                                          x.StartsWith("R") ? x[1..] :
                                          x;

                                      return int.TryParse(s, out int num) ? num : 0;
                                  })
                                  .ToArray();

            int position = 50;
            int hits50 = 0;

            foreach (var number in numbers)
            {
                if (Math.Abs(number) > 100)
                    hits50 += Math.Abs(number) / 100;

                position += number % 100;

                if (position < 0 || position > 100)
                {
                    hits50++;

                    if (position < 0)
                        position = 100 + position;
                    else
                        position = position - 100;
                }

                if (position == 0 || position == 100)
                    hits50++;
            }

            return hits50.ToString();
        }
    }
}
