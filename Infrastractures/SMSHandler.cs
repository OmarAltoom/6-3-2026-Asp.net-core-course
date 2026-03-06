using System;
using System.Collections.Generic;
using System.Text;

namespace Pioneersacademy.Infrastractures
{
    public class SMSHandler
    {
        public void SendSMS(string phoneNumber, string message)
        {
            // Implement SMS sending logic here
            Console.WriteLine($"SMS sent to: {phoneNumber}");
            Console.WriteLine($"Message: {message}");
        }
    }
}
