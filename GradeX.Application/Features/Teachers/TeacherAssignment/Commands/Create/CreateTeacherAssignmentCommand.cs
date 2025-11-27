
namespace GradeX.Application.Features.TeacherAssignments.Commands.Create
{
    public class CreateTeacherAssignmentCommand : IRequest<ResponseResult<TeacherAssignmentDto>>
    {

        public CreateTeacherAssignmentDto Dto { get; set; }


    }
}


