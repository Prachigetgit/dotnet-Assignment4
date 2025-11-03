using Assignment4;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment4
{
    internal class Employee
    {
        private double basicSalary;
        public double BasicSalary
        {
            set { basicSalary = value; }
        }
        public double TotalSalary
        {
            get { return basicSalary + (basicSalary * 0.20); }
        }
    }
}
class Q3_Employee
{
    public static void Demo()
    {
        Employee emp = new Employee { BasicSalary = 30000 };
        Console.WriteLine("Total Salary: " + emp.TotalSalary);
    }
}
}
