using Ardalis.Result;
using GradeX.Application.Helpers;

namespace GradeX.Application.Features.Parent.Command.ResendOtp
{
    public class ResendOtpHandler( IOTPService _oTPService) : IRequestHandler<ResendOtpCommand, Ardalis.Result.Result<string>>
    {


        public async Task<Ardalis.Result.Result<string>> Handle(ResendOtpCommand request, CancellationToken cancellationToken)
        {


            var user = await _oTPService.ResendOtpAsync(request.PhoneNumber);
            if (!user.IsSuccess)
            {
                var errors = string.Join(", ", user.Errors);
                return Result.Error(errors);
            }

            return Ardalis.Result.Result.Success(request.PhoneNumber, "OTP_SENT");
        }
    }

}