using Ardalis.Result;
using GradeX.Application.Features.Parent.Command.ResendOtp;
using GradeX.Application.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GradeX.Application.Features.Parent.Command.ConfiremOtp
{
    public class ConfiremOtpHandler(IOTPService _oTPService) : IRequestHandler<ConfiremOtpCommand, Ardalis.Result.Result<string>>
    {


        public async Task<Ardalis.Result.Result<string>> Handle(ConfiremOtpCommand request, CancellationToken cancellationToken)
        {


            var user = await _oTPService.OtpConsumptionAsync(request.PhoneNumber,request.Otp);
            if (!user.IsSuccess)
            {
                var errors = string.Join(", ", user.Errors);
                return Result.Error(errors);
            }


            return Ardalis.Result.Result.Success(request.PhoneNumber, "OTP_CONFIREMD");
        }
    }

}