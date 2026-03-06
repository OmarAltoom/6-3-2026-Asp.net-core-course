using System;
using System.Collections.Generic;
using System.Text;

namespace Pioneersacademy.Infrastractures
{
    public class MailHandler
    {
        public void SendEmail(string to, string subject, string body)
        {
            // Implement email sending logic here
            Console.WriteLine($"Email sent to: {to}");
            Console.WriteLine($"Subject: {subject}");
            Console.WriteLine($"Body: {body}");
        }
    }
}
