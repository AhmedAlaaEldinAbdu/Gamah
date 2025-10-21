using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GradeX.Application.Features.Parent.Command.ConfiremOtp
{
    public class ConfiremOtpCommand :IRequest<Ardalis.Result.Result<string>>
    {
        public string PhoneNumber { get; set; }
        public string Otp { get; set; }

    }
}
