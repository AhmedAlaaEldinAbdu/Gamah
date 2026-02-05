
namespace GradeX.Application.Features.StudentInterviews.Commands.Create
{
    public class CreateStudentInterviewCommand : IRequest<ResponseResult<StudentInterviewDto>>
    {

        public CreateStudentInterviewDto Dto { get; set; }


    }
}


