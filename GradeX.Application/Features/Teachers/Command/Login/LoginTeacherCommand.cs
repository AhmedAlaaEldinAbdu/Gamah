using GradeX.Application.Features.Teachers.Dto;
using GradeX.Application.Helpers.Dto;

namespace GradeX.Application.Features.Teachers.Command.Login
{
    public class LoginTeacherCommand : IRequest<TeacherResponseResult<GetTeacherByIdDto>>
    {
        public LoginRequestDTO DTO { get; set; }
    }
}
