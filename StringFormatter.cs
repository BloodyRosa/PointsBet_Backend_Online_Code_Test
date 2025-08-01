// using System.Text;

// namespace PointsBet_Backend_Online_Code_Test
// {

//     /*
//     Improve a block of code as you see fit in C#.
//     You may make any improvements you see fit, for example:
//       - Cleaning up code
//       - Removing redundancy
//       - Refactoring / simplifying
//       - Fixing typos
//       - Any other light-weight optimisation
//     */
//     public class StringFormatter
//     {

//         //Code to improve
//         public static string ToCommaSepatatedList(string[] items, string quote)
//         {
//             StringBuilder qry = new StringBuilder(string.Format("{0}{1}{0}", quote, items[0]));

//             if (items.Length > 1)
//             {
//                 for (int i = 1; i < items.Length; i++)
//                 {
//                     qry.Append(string.Format(", {0}{1}{0}", quote, items[i]));
//                 }
//             }

//             return qry.ToString();
//         }
//     }
// }

using System;
using System.Linq;

namespace PointsBet_Backend_Online_Code_Test
{
    public static class StringFormatter
    {
        public static ToCommaSeperatedList(string[] items, string quote)
        {
            if (items == null)
            {
                Console.WriteLine("items is null");
                return string.Empty;
            }

            if (items.length == 0)
            {
                Console.WriteLine("items is empty");
                return string.Empty;
            }

            return string.Join(",", items.Select(item => $"{quote}{item}{quote}"));
        }
    }
}