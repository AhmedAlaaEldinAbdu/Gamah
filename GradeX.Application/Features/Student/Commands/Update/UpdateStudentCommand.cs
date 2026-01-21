
namespace GradeX.Application.Features.Students.Commands.Update
{
    public class UpdateStudentCommand : IRequest<ResponseResult<StudentDto>>
    {
        public Guid Id { get; set; }
        public string? ProfilePicturePath { get; set; }
        public CreateStudentDto Dto { get; set; }

    }
}