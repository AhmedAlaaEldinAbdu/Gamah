using GradeX.Application.Common.Response.Exceptions;
using GradeX.Application.Features.UserManagement.Users.EventHandlers.ForgetPassword.RequestForgetPassword;

public class RequestForgetPasswordLandingHandler(
    IOTPService _oTPService,
    IStringLocalizer<SharedResource> _localizer) :
    IRequestHandler<RequestForgetPasswordLandingCommand, ResponseResult<bool>>
{
    public async Task<ResponseResult<bool>> Handle(
        RequestForgetPasswordLandingCommand request,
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

            return ResponseResult<bool>.Success(true, _localizer["OTP_SENT"]);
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
        return ResponseResult<bool>.Success(true, _localizer["OTP_SENT"]);
    }
}