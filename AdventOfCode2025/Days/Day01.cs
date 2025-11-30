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
            
            string[] lines = input.Split('\n', StringSplitOptions.RemoveEmptyEntries);

            List<int> listA = [];
            List<int> listB = [];


            foreach (string line in lines)
            {
                var numbers = line.Split("   ");
                listA.Add(int.Parse(numbers[0]));
                listB.Add(int.Parse(numbers[1]));
            }


            listA.Sort();
            listB.Sort();

            int sumDistance = 0;

            for (int i = 0; i < listA.Count; i++)
            {
                int distance = Math.Abs(listA[i] - listB[i]);
                sumDistance += distance;
            }

            return sumDistance.ToString();
        }

        public static async Task<string> Part2()
        {
            return "test";
        }
    }
}
