using GradeX.Application.Common.Response.Exceptions;
using GradeX.Application.Features.Teachers.Dto;
using GradeX.Application.Features.Teachers.Query.GetById;
using GradeX.Application.Helpers;
using GradeX.Application.Helpers.Interface;
using Microsoft.Extensions.Localization;

namespace GradeX.Application.Features.Teachers.Command.ConfirmOtp
{
    public class ConfirmOtpTeacherHandler(
        ITokenService tokenService,
        IMediator mediator,
        IOTPService otpService, IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<ConfirmOtpTeacherCommand, TeacherResponseResult<TokenDto>>
    {
        public async Task<TeacherResponseResult<TokenDto>> Handle(
            ConfirmOtpTeacherCommand request,
            CancellationToken cancellationToken)
        {
            var user = await otpService.OtpConsumptionAsync(
                request.PhoneNumber,
                request.CountryCode,
                request.Otp);

            if (!user.IsSuccess)
            {
                var error = user.Errors.First();

                var details = new List<details>
                {
                    new()
                    {
                        parameter = "otp",
                        message = _localizer[error]
                    }
                };
                throw new UnauthenticatedException(
                    "OTP_FAILED",
                    _localizer,
                    details
                );
            }

            var token = await tokenService.GenerateJwtTokenAsync(user);

            var teacher = await mediator.Send(new GetTeacherByIdMobileQuery());

            var tokenDto = new TokenDto
            {
                Token = teacher.Data.PhoneNumberConfirmed ? token : string.Empty
            };

            return TeacherResponseResult<TokenDto>.Success(tokenDto, _localizer["OTP_CONFIRMED"]);
        }
    }
}