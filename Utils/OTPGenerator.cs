using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Utils
{
    public class OTPGenerator
    {
        internal static int GenerateOTP(int length)
        {
            Random random = new Random();
            int otp = random.Next(1000, 9999);
            return otp;
        }
    }
}