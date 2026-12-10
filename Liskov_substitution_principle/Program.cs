namespace Liskov_substitution_principle
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //var account = new Before.FixedDepositAccount("youssef", 10_000); 
            //account.Withdraw(1000);
            //Console.ReadKey();

            var account = new After.FixedDepositAccount("youssef", 10_000);
            account.Deposit(1000);
            account.Withdraw(1000); // make error in compile time
            Console.ReadKey();
        }
    }
}
