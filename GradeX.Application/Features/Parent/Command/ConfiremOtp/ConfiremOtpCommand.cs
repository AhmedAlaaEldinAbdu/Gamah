using GradeX.Application.Common.Response;
using GradeX.Application.Features.Parent.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GradeX.Application.Features.Parent.Command.ConfiremOtp
{
    public class ConfiremOtpCommand :IRequest<ResponseResult<GetParentByIdDto>>
    {
        public string CountryCode { get; set; }
        public string PhoneNumber { get; set; }
        public string Otp { get; set; }

    }
}
