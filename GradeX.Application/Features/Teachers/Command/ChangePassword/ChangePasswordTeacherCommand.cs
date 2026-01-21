using GradeX.Application.Helpers.Dto;

namespace GradeX.Application.Features.Teachers.Command.ChangePassword
{
    public class ChangePasswordTeacherCommand : IRequest<TeacherResponseResult<bool>>
    {
        public ChangePasswordDTO DTO { get; set; }
    }
}
