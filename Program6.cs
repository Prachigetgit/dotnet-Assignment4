using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment4
{
    delegate int Operation(int a, int b);

    class Q6_Operation
    {
        public static void Demo()
        {
            Operation add = (a, b) => a + b;
            Operation sub = (a, b) => a - b;

            Console.Write("Enter first number: ");
            int x = int.Parse(Console.ReadLine());
            Console.Write("Enter second number: ");
            int y = int.Parse(Console.ReadLine());

            Console.WriteLine("Addition: " + add(x, y));
            Console.WriteLine("Subtraction: " + sub(x, y));
        }
    }
}
