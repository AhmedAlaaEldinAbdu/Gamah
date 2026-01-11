using GradeX.Application.Common.Response.Exceptions;
using GradeX.Application.Helpers.Interface;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace GradeX.Application.Features.Teachers.Command.ForgetPassword.ResetPassword
{
    public class ResetPasswordTeacherHandler : IRequestHandler<ResetPasswordTeacherCommand, TeacherResponseResult<bool>>
    {
        private readonly IPasswordService _passwordService;

        public ResetPasswordTeacherHandler(IPasswordService passwordService)
        {
            _passwordService = passwordService;
        }

        public async Task<TeacherResponseResult<bool>> Handle(ResetPasswordTeacherCommand request, CancellationToken cancellationToken)
        {
            var token = request.dTO.ResetToken;

            if (string.IsNullOrEmpty(token))
            {
                throw new UnauthenticatedException(
                    "RESET_PASSWORD_FAILED",
                    new List<details> { new details { parameter = "ResetToken", message = "TOKEN_MISSING" } });
            }

            var jwtToken = new JwtSecurityTokenHandler().ReadJwtToken(token);

            // نبحث عن الـ claim الخاص بالـ userId
            var userId = jwtToken.Claims.FirstOrDefault(c =>
                c.Type == "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier" ||
                c.Type == ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userId))
            {
                throw new UnauthenticatedException(
                    "RESET_PASSWORD_FAILED",
                    new List<details> { new details { parameter = "ResetToken", message = "INVALID_TOKEN" } });
            }

            // إعادة تعيين الباسورد
            var result = await _passwordService.ResetPasswordTeacherAsync(request.dTO, userId);

            if (!result.IsSuccess)
            {
                var errorDetails = result.Errors.Select(e => new details
                {
                    parameter = "ResetPassword",
                    message = e
                }).ToList();

                throw new UnauthenticatedException("RESET_PASSWORD_FAILED", errorDetails);
            }

            return TeacherResponseResult<bool>.Success(true, "RESET_PASSWORD_SUCCESSFULY");
        }
    }
}