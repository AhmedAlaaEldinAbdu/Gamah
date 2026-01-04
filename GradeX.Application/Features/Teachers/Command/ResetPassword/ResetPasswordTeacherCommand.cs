using GradeX.Application.Helpers.Dto;

namespace GradeX.Application.Features.Teachers.Command.ResetPassword
{
    public class ResetPasswordTeacherCommand : IRequest<TeacherResponseResult<bool>>
    {
        public ResetPasswordRequestDTO dTO { get; set; }
    }
}
