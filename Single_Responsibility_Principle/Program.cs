using Single_Responsibility_Principle.After;

namespace Single_Responsibility_Principle;

internal class Program
{
    static void Main(string[] args)
    {
        var account = new Account("Youssef", "Youssef@gmail.com", 1000);
        var emailClient = new EmailClient();
        var accountService = new AccountService(account, emailClient);

        accountService.Deposit(account, 500m);
        accountService.Withdraw(account, 200m);
        accountService.Withdraw(account, 2000m);
    }
}
