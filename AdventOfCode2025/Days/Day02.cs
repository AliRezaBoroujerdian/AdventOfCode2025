using System;
using System.Collections.Generic;
using System.Text;
using static System.Net.Mime.MediaTypeNames;

namespace AdventOfCode2025.Days
{
    internal class Day02
    {
        public static async Task<string> Part1(string input)
        {
            //input = input.TrimEnd('\n', '\r');

            string number = "";

            long start = 0;
            long end;

            //List<int> numbers = [];

            int mirror = 0;
            long sum = 0;


            foreach (char @char in input)
            {
                if (@char == '-')
                {
                    start = long.Parse(number);
                    number = "";
                    continue;
                }

                if (@char == ',' || @char == '\n')
                {
                    end = long.Parse(number);
                    number = "";

                    Console.WriteLine($"{start}-{end}");


                    for (long i = start; i <= end; i++)
                    {
                        string item = i.ToString();
                        if (item.Length % 2 == 0)
                        {
                            if (item[..(item.Length / 2)] == item[(item.Length / 2)..])
                            {
                                mirror++;
                                sum += long.Parse(item);
                                Console.WriteLine(item);
                                Console.WriteLine(sum);
                                Console.WriteLine("========================");
                            }
                        }
                    }

                    continue;

                }

                number += @char;

            }
            return sum.ToString();
        }



        public static async Task<string> Part2(string input)
        {
            string number = "";

            long start = 0;
            long end;

            int mirror = 0;
            long sum = 0;


            foreach (char @char in input)
            {
                if (@char == '-')
                {
                    start = long.Parse(number);
                    number = "";
                    continue;
                }

                if (@char == ',' || @char == '\n')
                {
                    end = long.Parse(number);
                    number = "";


                    for (long i = start; i <= end; i++)
                    {
                        string item = i.ToString();

                        for (int j = 0; j < item.Length / 2; j++)
                        {
                            if (!(item.Length % (j + 1) == 0))
                                continue;


                            bool mirrorFlag = true;

                            for (int k = j + 1; k + j < item.Length; k += j + 1)
                            {
                                if (!(item.Substring(0, j + 1) == item.Substring(k, j + 1)))
                                {
                                    mirrorFlag = false;
                                    break;
                                }
                            }
                            if (mirrorFlag)
                            {
                                sum += long.Parse(item);
                                break;
                            }
                        }
                    }

                    continue;

                }

                number += @char;

            }




            return sum.ToString();
        }
    }
}
