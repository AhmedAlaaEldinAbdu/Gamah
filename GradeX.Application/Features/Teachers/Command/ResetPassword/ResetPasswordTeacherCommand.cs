using GradeX.Application.Features.Teachers.Dto;
using GradeX.Application.Helpers.Dto;

namespace GradeX.Application.Features.Teachers.Command.ResetPassword
{
    public class ResetPasswordTeacherCommand : IRequest<TeacherResponseResult<GetTeacherByIdDto>>
    {
        public ResetPasswordRequestDTO dTO { get; set; }
    }
}
