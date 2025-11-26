
namespace GradeX.Application.Features.Interviews.Commands.Create
{
    public class CreateInterviewCommand : IRequest<ResponseResult<InterviewDto>>
    {

        public CreateInterviewDto Dto { get; set; }


    }
}


