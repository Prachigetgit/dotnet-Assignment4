using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment4
{
    delegate string FormatText(string s);

    class Q7_FormatText
    {
        public static void Demo()
        {
            FormatText upper = str => str.ToUpper();
            FormatText lower = str => str.ToLower();

            string input = "Hello World";
            Console.WriteLine("Uppercase: " + upper(input));
            Console.WriteLine("Lowercase: " + lower(input));
        }
    }
}
