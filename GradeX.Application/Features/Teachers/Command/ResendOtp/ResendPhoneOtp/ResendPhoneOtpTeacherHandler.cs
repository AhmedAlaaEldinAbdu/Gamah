using GradeX.Application.Common.Response.Exceptions;
using GradeX.Application.Helpers;

namespace GradeX.Application.Features.Teachers.Command.ResendOtp.ResendPhoneOtp
{
    public class ResendPhoneOtpTeacherHandler(IOTPService _oTPService)
        : IRequestHandler<ResendPhoneOtpTeacherCommand, TeacherResponseResult<bool>>
    {
        public async Task<TeacherResponseResult<bool>> Handle(ResendPhoneOtpTeacherCommand request, CancellationToken cancellationToken)
        {
            var user = await _oTPService.ResendOtpAsync(request.PhoneNumber, request.CountryCode);
            if (!user.IsSuccess)
            {
                var errorDetails = user.Errors.Select(e => new details
                {
                    parameter = "ResendOtp",
                    message = e
                }).ToList();

                throw new UnauthenticatedException(
                    "RESEND_OTP_FAILED",
                    errorDetails
                );
            }
            return TeacherResponseResult<bool>.Success(true, "OTP_SENT");
        }
    }
}
