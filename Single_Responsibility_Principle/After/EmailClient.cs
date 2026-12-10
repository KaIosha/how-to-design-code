using System;
using System.Collections.Generic;
using System.Text;

namespace Single_Responsibility_Principle.After
{
    internal class EmailClient
    {
        public void SendEmail(Account account,string transactionMessage)
        {
            // mock sending an email to the user
            Console.WriteLine(
                $"\n\n\nTo: {account.Email}\n{transactionMessage}" +
                $"Tanks for using our banking services!"
                );
        }
    }
}
