using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NumberSorter
{
    public static class NumberSorter
    {
        public static int SortDescending(int number)
        {
            string sorted = string.Concat(
                number.ToString()
                      .OrderByDescending(c => c)
            );

            return int.Parse(sorted);
        }
    }
}
