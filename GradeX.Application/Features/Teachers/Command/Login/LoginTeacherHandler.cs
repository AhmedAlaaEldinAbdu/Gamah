using GradeX.Application.Common.Response.Exceptions;
using GradeX.Application.Features.Teachers.Dto;
using GradeX.Application.Helpers.Dto;
using GradeX.Application.Helpers.Interface;
using GradeX.Domain.Entities.UserManagement;
using Microsoft.AspNetCore.Identity;

namespace GradeX.Application.Features.Teachers.Command.Login
{
    public class LoginTeacherHandler(UserManager<ApplicationUser> _userManager, ILoginService _loginService)
        : IRequestHandler<LoginTeacherCommand, TeacherResponseResult<TokenDto>>
    {
        public async Task<TeacherResponseResult<TokenDto>> Handle(LoginTeacherCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var user = await _loginService.LoginAsync(new LoginRequestDTO { PhoneNumber = request.DTO.PhoneNumber, Password = request.DTO.Password, CountryCode = request.DTO.CountryCode });

                if (!user.IsSuccess)
                {
                    var errorDetails = user.Errors.Select(e => new details
                    {
                        parameter = "login",
                        message = e
                    }).ToList();

                    throw new UnauthenticatedException(
                        "LOGIN_FAILED",
                        errorDetails
                    );
                }

                var check = await _userManager.Users
                 .AsNoTracking()
                 .Where(x =>
                     x.PhoneNumber == request.DTO.PhoneNumber &&
                     x.CountryCode == request.DTO.CountryCode)
                 .Select(x => new
                 {
                     x.PhoneNumberConfirmed
                 })
                 .FirstAsync(cancellationToken);

                var tokenDto = new TokenDto
                {
                    Token = check.PhoneNumberConfirmed ? user.Value : ""
                };

                return TeacherResponseResult<TokenDto>.Success(tokenDto, "LOGIN_SUCCESSFULY");
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
