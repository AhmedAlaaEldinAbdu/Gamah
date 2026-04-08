using GradeX.Application.Common.Response.Exceptions;
using GradeX.Application.Features.Teachers.Command.ForgetPassword.RequestForgetPassword;
using GradeX.Application.Helpers;
using Microsoft.Extensions.Localization;

public class RequestForgetPasswordHandler(
    IOTPService _oTPService,
    IStringLocalizer<SharedResource> _localizer) :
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
                    message = _localizer[e]
                }).ToList();

                throw new UnauthenticatedException(
                    "RESEND_OTP_FAILED",
                    _localizer,
                    errorDetails
                );
            }

            return TeacherResponseResult<bool>.Success(true, _localizer["OTP_SENT"]);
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
                    message = _localizer[e]
                }).ToList();

                throw new UnauthenticatedException(
                    "RESEND_OTP_FAILED",
                    _localizer,
                    errorDetails
                );
            }
        }
        return TeacherResponseResult<bool>.Success(true, _localizer["OTP_SENT"]);
    }
}