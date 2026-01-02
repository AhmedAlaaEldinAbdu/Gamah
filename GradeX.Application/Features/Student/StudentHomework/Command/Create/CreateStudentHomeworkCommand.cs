

using GradeX.Application.Features.StudentHomework.Dto;

namespace GradeX.Application.Features.StudentHomework.Command.Create
{
    public class CreateStudentHomeworkCommand : IRequest<ResponseResult<StudentHomeworkDto>>
    {
        public CreateStudentHomeworkDto Dto { get; set; }

        public CreateStudentHomeworkCommand(CreateStudentHomeworkDto dto)
        {
            Dto = dto;
        }
    }
}
