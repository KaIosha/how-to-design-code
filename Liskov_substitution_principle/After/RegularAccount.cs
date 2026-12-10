
namespace Liskov_substitution_principle.After;

abstract class RegularAccount : Account
{
    public RegularAccount(string name, decimal balance) : base(name, balance)
    {
    }
    public abstract void Withdraw(decimal amount);
}
