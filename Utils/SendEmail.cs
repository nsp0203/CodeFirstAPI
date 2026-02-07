using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net.Configuration;
using System.Net.Mail;
using System.Web;

namespace Utils
{

    class SendEmail
    {
        /// <summary>
        /// Used to Send Email to the Specified Email Address
        /// </summary>
        /// <param name="Subject"></param>
        /// <param name="Body"></param>
        /// <param name="ToAddress"></param>
        internal static void SendEmailToUser(string Subject, string Body, string ToAddress)
        {
            string HostName = ConfigurationManager.AppSettings["SmtpHost"];
            int Port = int.Parse(ConfigurationManager.AppSettings["Port"]);
            string SenderAddress = ConfigurationManager.AppSettings["SenderEmail"];
            string SenderPassword = ConfigurationManager.AppSettings["SenderPassword"];
            MailMessage mail = new MailMessage();
            mail.From = new MailAddress(SenderAddress);
            mail.To.Add(ToAddress);
            mail.Subject = Subject;
            mail.Body = Body;
            mail.IsBodyHtml = true;

            SmtpClient client = new SmtpClient(HostName, Port);
            client.DeliveryMethod = SmtpDeliveryMethod.Network;
            client.UseDefaultCredentials = false;
            client.Credentials = new System.Net.NetworkCredential(SenderAddress, SenderPassword);
            client.EnableSsl = true;
            client.Send(mail);
        }
    }
}