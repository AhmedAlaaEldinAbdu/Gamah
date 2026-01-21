using GradeX.Application.Common.Response.Exceptions;
using GradeX.Application.Helpers.Dto;
using GradeX.Application.Helpers.Interface;

namespace GradeX.Application.Features.Teachers.Command.ForgetPassword.VerifyForgetPassword
{
    public class VerifyForgetPasswordHandler(
   IPasswordService _passwordService) :
    IRequestHandler<VerifyForgetPasswordCommand, TeacherResponseResult<VerifyForgetPasswordResponseDto>>
    {
        public async Task<TeacherResponseResult<VerifyForgetPasswordResponseDto>> Handle(
            VerifyForgetPasswordCommand request,
            CancellationToken cancellationToken)
        {
            var result = await _passwordService.VerifyForgetPassword(new VerifyForgetPasswordDto
            {
                Email = request.DTO.Email,
                PhoneNumber = request.DTO.PhoneNumber,
                CountryCode = request.DTO.CountryCode,
                Otp = request.DTO.Otp
            });

            if (!result.IsSuccess)
            {
                throw new UnauthenticatedException(
                    "UNAUTHENTICATED",
                    new List<details>
                    {
                    new details
                    {
                        parameter = "VerifyForgetPassword",
                        message = "INVALID_OTP"
                    }
                    });
            }

            return TeacherResponseResult<VerifyForgetPasswordResponseDto>.Success(
                result.Value,
                "OTP_VERIFIED_SUCCESSFULLY"
            );
        }
    }
}
