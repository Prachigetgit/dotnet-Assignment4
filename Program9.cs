using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment4
{
    delegate void ConvertTemperature(double celsius);

    class Q9_ConvertTemperature
    {
        public static void Demo()
        {
            ConvertTemperature toF = c => Console.WriteLine("Fahrenheit: " + ((c * 9 / 5) + 32));
            ConvertTemperature toK = c => Console.WriteLine("Kelvin: " + (c + 273.15));

            toF(25);
            toK(25);
        }
    }
}
