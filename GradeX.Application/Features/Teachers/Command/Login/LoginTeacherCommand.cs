using GradeX.Application.Features.Teachers.Dto;
using GradeX.Application.Helpers.Dto;

namespace GradeX.Application.Features.Teachers.Command.Login
{
    public class LoginTeacherCommand : IRequest<TeacherResponseResult<TokenDto>>
    {
        public LoginRequestDTO DTO { get; set; }
    }
}
