using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleAppFDETycoons
{
    class RBI
    {
        public virtual void Withdraw(int x)
        {
            Console.WriteLine("Withdrawn amount is " + x);

        }
        public virtual void Deposit(int y)
        {
            Console.WriteLine("Deposited amount is " + y);
        }
        public void Salary()
        {
            Console.WriteLine("Salary is 50000");
        }
    }
    class SBI : RBI
    {
        public override void Withdraw(int x)
        {
            Console.WriteLine("Withdrawn amount is " + x + " from SBI");
        }
        public override void Deposit(int y)
        {
            Console.WriteLine("Deposited amount is " + y + " in SBI");
        }
    }
}
