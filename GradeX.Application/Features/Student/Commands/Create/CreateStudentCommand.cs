
namespace GradeX.Application.Features.Students.Commands.Create
{
    public class CreateStudentCommand : IRequest<ResponseResult<StudentDto>>
    {

        public CreateStudentDto Dto { get; set; }


    }
}


