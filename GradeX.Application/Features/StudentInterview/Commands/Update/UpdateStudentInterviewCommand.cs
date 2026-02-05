
namespace GradeX.Application.Features.StudentInterviews.Commands.Update
{
    public class UpdateStudentInterviewCommand : IRequest<ResponseResult<StudentInterviewDto>>
    {
        public Guid Id { get; set; }

        public CreateStudentInterviewDto Dto { get; set; }

    }
}