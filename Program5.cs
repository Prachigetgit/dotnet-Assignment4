using Assignment4;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment4
{
    internal class Car
    {
        private int speed;
        public int Speed
        {
            get { return speed; }
            set
            {
                if (value > 180)
                    speed = 180;
                else
                    speed = value;
            }
        }
    }
}
class Q5_Car
{
    public static void Demo()
    {
        Car car = new Car();
        car.Speed = 150;
        Console.WriteLine("Speed set to 150 → " + car.Speed);
        car.Speed = 200;
        Console.WriteLine("Speed set to 200 → " + car.Speed);
    }
}