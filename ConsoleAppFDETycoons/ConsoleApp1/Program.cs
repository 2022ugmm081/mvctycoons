using ClassLibrary1;
namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World! Console App");
            BankingTransactions obj = new BankingTransactions();
            obj.chkBalance();
            obj.Transfer();
            obj.MiniStatement();
        }
    }
}
