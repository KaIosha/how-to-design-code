using System;
using System.Collections.Generic;
using System.Text;

namespace Single_Responsibility_Principle.After
{
    internal class AccountService
    {
        private readonly Account account;
        private readonly EmailClient _emailClient = new EmailClient();

        public AccountService(Account account, EmailClient emailClient)
        {
            
            this.account = account;
            this._emailClient = emailClient;
        }


        public void Deposit(Account account, decimal amount)
        {
            if (amount <= 0)
            {
                _emailClient.SendEmail(account, "Deposit amount must be positive.");
                return;
            }

            account.Balance += amount;
            _emailClient.SendEmail(account, $"Deposit of {amount} completed successfully. New balance: {account.Balance}.");
        }

        public void Withdraw(Account account, decimal amount)
        {
            if (amount <= 0)
            {
                _emailClient.SendEmail(account, "Withdrawal amount must be positive.");
                return;
            }

            if (account.Balance < amount)
            {
                _emailClient.SendEmail(account, "Insufficient funds for this transaction.");
                return;
            }

            account.Balance -= amount;
            _emailClient.SendEmail(account, $"Withdrawal of {amount} completed successfully. New balance: {account.Balance}.");
        }
    }
}
