using Assignment4;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment4
{
    internal class BankAccount
    {
        public decimal Balance { get; private set; }

        public void Deposit(decimal amount)
        {
            Balance += amount;
        }

        public void Withdraw(decimal amount)
        {
            if (amount <= Balance)
                Balance -= amount;
            else
                Console.WriteLine("Insufficient Balance!");
        }
    }
}
class Q1_BankAccount
{
    public static void Demo()
    {
        BankAccount acc = new BankAccount();
        acc.Deposit(1000);
        Console.WriteLine("Balance after deposit: " + acc.Balance);
        acc.Withdraw(500);
        Console.WriteLine("Balance after withdrawal: " + acc.Balance);
    }
}
}