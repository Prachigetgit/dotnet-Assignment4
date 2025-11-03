using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment4
{
    delegate void BillingOperation(double amount);

    class Q8_BillingOperation
    {
        public static void Demo()
        {
            double finalAmount = 0;

            BillingOperation showTotal = amt =>
            {
                Console.WriteLine("Original Price: " + amt);
                finalAmount = amt;
            };
            BillingOperation applyDiscount = amt =>
            {
                finalAmount = amt - (amt * 0.10);
                Console.WriteLine("After Discount: " + finalAmount);
            };
            BillingOperation addTax = amt =>
            {
                finalAmount = amt + (amt * 0.18);
                Console.WriteLine("After GST: " + finalAmount);
            };
            BillingOperation finalBill = amt =>
            {
                Console.WriteLine("Final Bill: " + finalAmount);
            };

            BillingOperation chain = showTotal + applyDiscount + addTax + finalBill;
            chain(5000);
        }
    }
}
