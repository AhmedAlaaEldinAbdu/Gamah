
namespace GradeX.Application.Features.TeacherAssignments.Commands.Update
{
    public class UpdateTeacherAssignmentCommand : IRequest<ResponseResult<TeacherAssignmentDto>>
    {
        public Guid Id { get; set; }

        public CreateTeacherAssignmentDto Dto { get; set; }

    }
}