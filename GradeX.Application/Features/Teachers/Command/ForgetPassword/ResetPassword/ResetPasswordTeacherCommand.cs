using GradeX.Application.Helpers.Dto;

namespace GradeX.Application.Features.Teachers.Command.ForgetPassword.ResetPassword
{
    public class ResetPasswordTeacherCommand : IRequest<TeacherResponseResult<bool>>
    {
        public ResetPasswordTeacherDto dTO { get; set; }
    }
}
