using GradeX.Application.Common.Response.Exceptions;
using GradeX.Application.Features.Teachers.Command.ForgetPassword.RequestForgetPassword;
using GradeX.Application.Helpers;

public class RequestForgetPasswordHandler(
    IOTPService _oTPService) :
    IRequestHandler<RequestForgetPasswordCommand, TeacherResponseResult<bool>>
{
    public async Task<TeacherResponseResult<bool>> Handle(
        RequestForgetPasswordCommand request,
        CancellationToken cancellationToken)
    {
        //Email OTP
        if (!string.IsNullOrWhiteSpace(request.DTO.Email))
        {
            var user = await _oTPService.ResendEmailOtpAsync(request.DTO.Email);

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
        //Phone OTP
        if (!string.IsNullOrWhiteSpace(request.DTO.PhoneNumber) &&
            !string.IsNullOrWhiteSpace(request.DTO.CountryCode))
        {
            var user = await _oTPService.ResendOtpAsync(
                request.DTO.PhoneNumber,
                request.DTO.CountryCode);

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
        }
        return TeacherResponseResult<bool>.Success(true, "OTP_SENT");
    }
}