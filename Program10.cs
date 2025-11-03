using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment4
{
    delegate void Notifier(string msg);

    class Q10_Notifier
    {
        public static void Demo()
        {
            Notifier sendEmail = msg => Console.WriteLine("Email sent: " + msg);
            Notifier sendSMS = msg => Console.WriteLine("SMS sent: " + msg);

            Notifier notifyAll = sendEmail + sendSMS;
            notifyAll("Assignment Submitted Successfully");
        }
    }
}