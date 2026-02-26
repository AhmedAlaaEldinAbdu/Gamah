using GradeX.Application.Common.Response.Exceptions;
using GradeX.Application.Features.Teachers.Dto;
using GradeX.Application.Helpers.Dto;
using GradeX.Application.Helpers.Interface;
using Microsoft.Extensions.Localization;

namespace GradeX.Application.Features.Teachers.Command.Login
{
    public class LoginTeacherHandler(ILoginService _loginService, IStringLocalizer<SharedResource> _localizer)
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
                        message = _localizer[e]
                    }).ToList();

                    throw new UnauthenticatedException(
                        "LOGIN_FAILED",
                        _localizer,
                        errorDetails
                    );
                }



                var tokenDto = new TokenDto
                {
                    Token = user.Value.PhoneNumberConfirmed ? user.Value.Token : ""
                };

                return TeacherResponseResult<TokenDto>.Success(tokenDto, _localizer["LOGIN_SUCCESSFULY"]);
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
