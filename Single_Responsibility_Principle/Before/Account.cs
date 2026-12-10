//namespace Single_Responsibility_Principle;

//class Account
//{
//    public string Name { get; set; }
//    public string Email { get; set; }
//    public decimal Balance { get; set; }

//    public Account(string name, string email, decimal balance)
//    {
//        Name = name;
//        Email = email;
//        Balance = balance;
//    }

//    public void MakeTransaction(decimal amount)
//    {
//        var transactionMessage = "";

//        //handle withdrawal and deposit transactions
//        if (amount < 0 && Balance + amount < 0)
//        {
//            transactionMessage = "Insufficient funds for this transaction.";
//        }
//        else
//        {
//            Balance += amount;
//            transactionMessage = $"Transaction of {amount} completed successfully. New balance: {Balance}.";
//        }


//        // mock sending an email to the user
//        Console.WriteLine(
//            $"\n\n\nt To: {Email}\nSubject: Transaction Confirmation\n\n{transactionMessage}" +
//            $"Tanks for using our banking services!"
//            );
//    }   
//}