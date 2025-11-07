using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GradeX.Application.Helpers
{
    public class VerifyOtpDTO
    {
        public string Otp { get; set; }
        public string PhoneNumber { get; set; }
        public string CountryCode { get; set; }

    }
}
