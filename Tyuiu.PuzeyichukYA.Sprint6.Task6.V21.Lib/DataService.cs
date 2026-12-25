
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.PuzeyichukYA.Sprint6.Task6.V21.Lib
{
    public class DataService : ISprint6Task6V21
    {
        public string CollectTextFromFile(string path)
        {
            string text = File.ReadAllText(path);

            MatchCollection matches = Regex.Matches(
                text,
                @"[\p{L}\p{M}]+(?:[-'’][\p{L}\p{M}]+)*"
            );

            List<string> result = new List<string>();

            foreach (Match match in matches)
            {
                // Ищем только строчную букву g
                if (match.Value.Contains('g'))
                {
                    result.Add(match.Value);
                }
            }

            return string.Join(" ", result);
        }
    }
}
