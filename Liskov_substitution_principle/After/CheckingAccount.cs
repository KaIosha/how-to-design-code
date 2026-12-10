
namespace Liskov_substitution_principle.After;

class CheckingAccount : RegularAccount
{
    public CheckingAccount(string name, decimal balance) : base(name, balance)
    {
    }

    public override void Deposit(decimal amount)
    {
        Balance += amount;
    }

    public override void Withdraw(decimal amount)
    {
        if (amount > 1000)
        {
            Console.WriteLine("Withdrawal amount exceeds the limit of 1000.");
            return;
        }
        Balance -= amount;
    }
}
