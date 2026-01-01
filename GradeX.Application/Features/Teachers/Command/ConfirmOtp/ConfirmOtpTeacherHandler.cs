using GradeX.Application.Common.Response.Exceptions;
using GradeX.Application.Features.Teachers.Dto;
using GradeX.Application.Features.Teachers.Query.GetById;
using GradeX.Application.Helpers;
using GradeX.Application.Helpers.Interface;

namespace GradeX.Application.Features.Teachers.Command.ConfirmOtp
{
    public class ConfirmOtpTeacherHandler(
        ITokenService tokenService,
        IMediator mediator,
        IOTPService otpService)
        : IRequestHandler<ConfirmOtpTeacherCommand, TeacherResponseResult<GetTeacherByIdDto>>
    {
        public async Task<TeacherResponseResult<GetTeacherByIdDto>> Handle(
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
                        message = error
                    }
                };
                throw new UnauthenticatedException(
                    "OTP_FAILED",
                    details
                );
            }

            var token = await tokenService.GenerateJwtTokenAsync(user);

            var response = await mediator.Send(
                new GetTeacherByIdMobileQuery { UserId = user.Value.Id },
                cancellationToken);

            response.Data.Token =
                response.Data.PhoneNumberConfirmed ? token : string.Empty;

            return TeacherResponseResult<GetTeacherByIdDto>
                .Success(response.Data, "OTP_CONFIRMED");
        }
    }
}