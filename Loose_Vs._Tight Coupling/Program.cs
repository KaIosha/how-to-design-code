namespace Loose_Vs._Tight_Coupling;

internal class Program
{
    static void Main(string[] args)
    {
        //NotificationService notificationService = new NotificationService(new EmailService(), new SMSservice());
        //notificationService.Notify();


        NotificationService notificationService1 = new NotificationService(new SMSservice());
        // Or
        NotificationService notificationService2 = new NotificationService(new EmailService());

        notificationService1.Notify();
        notificationService2.Notify();
        Console.ReadKey();
    }
}


#region Tight Coupling 
//class EmailService
//{
//    public void SendEmail()
//    {
//        Console.WriteLine("Email sent.");
//    }
//}
//class SMSservice
//{
//    public void SendSMS()
//    {
//        Console.WriteLine("SMS sent.");
//    }
//}


//class NotificationService
//{
//    private readonly EmailService _emailService;
//    private readonly SMSservice _smsService;

//    public NotificationService()
//    {
//    }
//    public NotificationService(EmailService emailService, SMSservice smsService)
//    {
//        _emailService = emailService;
//        _smsService = smsService;
//    }

//    public void Notify()
//    {
//        _emailService.SendEmail();
//        _smsService.SendSMS();
//    }
//}

#endregion



interface INotificationService
{
    void Send();
}
class EmailService : INotificationService
{
    public void Send()
    {
        Console.WriteLine("Email sent.");
    }
}
class SMSservice : INotificationService
{
    public void Send()
    {
        Console.WriteLine("SMS sent.");
    }
}

class NotificationService 
{
    private readonly INotificationService _notificationServices;

    public NotificationService(INotificationService notificationServices)
    {
        _notificationServices = notificationServices;
    }
    public void Notify()
    {
        _notificationServices.Send();
    }
}
