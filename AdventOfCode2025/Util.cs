using AdventOfCode2025.Days;
using System;
using System.Collections.Generic;
using System.Text;

namespace AdventOfCode2025
{
    internal class Util
    {
       public static async Task<string> ReadFromSite(int day)
        {
            var session = "";

            using var client = new HttpClient();
            client.DefaultRequestHeaders.Add("Cookie", $"session={session}");
            client.DefaultRequestHeaders.UserAgent.ParseAdd("AoCDownloader/1.0 (+https://github.com/AliRezaBoroujerdian)");


            var url = $"https://adventofcode.com/2025/day/{day}/input";
            var response = await client.GetAsync(url);
            return await response.Content.ReadAsStringAsync();
        }


        public static async Task<string> ReadFromFile(int day)
        {
            string path = @$"D{day}.txt";
            return await File.OpenText(path).ReadToEndAsync();
        }


        public static async Task<string> ReadExampleFromFile(int day, int part)
        {
            string path = @$"D{day}E{part}.txt";
            return await File.OpenText(path).ReadToEndAsync();
        }
    }
}
