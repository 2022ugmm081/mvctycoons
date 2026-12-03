using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleAppFDETycoons
{
    class Accenture
    {
        public virtual void DeptWiseSalary()
        {
            Console.WriteLine("Salary of Accenture Employees");

        }

    }
    class AccentureIT : Accenture
    {
        public override void DeptWiseSalary()
        {
            Console.WriteLine("Salary of Accenture IT Employees is 60000");
        }
    }
    class AccentureHR : Accenture
    {
        public override void DeptWiseSalary()
        {
            Console.WriteLine("Salary of Accenture HR Employees is 50000");
        }
    }
    class AccentureFinance : Accenture
    {
        public override void DeptWiseSalary()
        {
            Console.WriteLine("Salary of Accenture Finance Employees is 70000");
        }
    }
    class AccentureMarketing : Accenture
    {
        public override void DeptWiseSalary()
        {
            Console.WriteLine("Salary of Accenture Marketing Employees is 55000");
        }
    }
    class AccentureSales : Accenture
    {
        public override void DeptWiseSalary()
        {
            Console.WriteLine("Salary of Accenture Sales Employees is 65000");
        }
    }
}
