
namespace GradeX.Application.Features.Interviews.Commands.Update
{
    public class UpdateInterviewCommand : IRequest<ResponseResult<InterviewDto>>
    {
        public Guid Id { get; set; }

        public CreateInterviewDto Dto { get; set; }

    }
}