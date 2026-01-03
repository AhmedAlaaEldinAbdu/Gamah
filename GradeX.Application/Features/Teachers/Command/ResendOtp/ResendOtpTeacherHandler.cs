using GradeX.Application.Common.Response.Exceptions;
using GradeX.Application.Helpers;

namespace GradeX.Application.Features.Teachers.Command.ResendOtp
{
    internal class ResendOtpTeacherHandler(IMediator _mediator, IOTPService _oTPService)
        : IRequestHandler<ResendOtpTeacherCommand, TeacherResponseResult<bool>>
    {
        public async Task<TeacherResponseResult<bool>> Handle(ResendOtpTeacherCommand request, CancellationToken cancellationToken)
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
