
namespace Liskov_substitution_principle.Before;

internal abstract class Account
{
    protected Account(string name, decimal balance)
    {
        Name = name;
        Balance = balance;
    }
    public string Name { get; set; }
    public decimal Balance { get; set; }
    public abstract void Withdraw(decimal amount);
    public abstract void Deposit(decimal amount);
}
