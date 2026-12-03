using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleAppFDETycoons
{
    abstract class Banking
    {
        //abstract Method 
        //only a dec not a body
        public abstract void Withdraw(int x);
        public abstract void Deposit(int y);
    }
}
