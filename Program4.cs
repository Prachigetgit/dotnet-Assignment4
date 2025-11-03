using Assignment4;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment4
{
    internal class Product
    {
        public double Price { get; set; }
        public double Discount { get; set; }

        public double FinalPrice()
        {
            return Price - (Price * Discount / 100);
        }
    }
}
class Q4_Product
{
    public static void Demo()
    {
        Product p = new Product { Price = 2000, Discount = 10 };
        Console.WriteLine("Final Price: " + p.FinalPrice());
    }
}
}
