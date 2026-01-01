using GradeX.Application.Features.Teachers.Dto;
using GradeX.Application.Helpers.Dto;

namespace GradeX.Application.Features.Teachers.Command.ChangePassword
{
    public class ChangePasswordTeacherCommand : IRequest<TeacherResponseResult<GetTeacherByIdDto>>
    {
        public ChangePasswordDTO DTO { get; set; }
    }
}
