using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace StringSorterLogic
{
    internal class StringSorterLogic
    {

    }

    public static class StringSorter
    {
        public static string[] Sort(string[] input)
        {
            return input
                .OrderBy(x => GetPrefix(x))
                .ThenBy(x => GetNumber(x))
                .ToArray();
        }

        private static string GetPrefix(string text)
        {
            Match match = Regex.Match(text, @"^[A-Za-z]+");
            return match.Value;
        }

        private static int GetNumber(string text)
        {
            Match match = Regex.Match(text, @"\d+");

            if (!match.Success)
                return 0;

            return int.Parse(match.Value);
        }
    }
}

