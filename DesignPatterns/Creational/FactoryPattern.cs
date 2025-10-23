using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CBAInterviewPrep.DesignPatterns.Creational
{
    public class FactoryPattern
    {
    }
    public interface INotification
    {
        void Notify(string message);
    }
    public class SMSNotification : INotification 
    { 
        public void Notify(string Message)
        {
            Console.WriteLine($"SMS Sent: {Message}");
        }
    }

    public class EmailNotification : INotification
    {
        public void Notify(string Message)
        {
            Console.WriteLine($"Email Sent: {Message}");
        }
    }
    public class NotificationFactory
    {
        public static INotification CreateNotifcation(string type)
        {
            switch(type)
            {
                case "SMS":
                    return new SMSNotification();
                case "Email":
                    return new EmailNotification();
                default:
                    return new SMSNotification();

            }
        }
    }

}
