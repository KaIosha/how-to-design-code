
namespace Liskov_substitution_principle.Before;

class FixedDepositAccount : Account
{
    public FixedDepositAccount(string name, decimal balance) : base(name, balance)
    {
    }
    public override void Withdraw(decimal amount)
    {
        throw new NotSupportedException("Withdrawals are not allowed from a fixed deposit account.");
    }
    public override void Deposit(decimal amount)
    {
        Balance += amount;
    }
}