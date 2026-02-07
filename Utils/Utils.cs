using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Utils
{
    public class Utils
    {
        public static void SendMail(string Subject, string Body, string ToAddress)
        {
            SendEmail.SendEmailToUser(Subject, Body, ToAddress);
        }

        public static int GetOTP(int length)
        {
            return OTPGenerator.GenerateOTP(length);
        }
    }
}