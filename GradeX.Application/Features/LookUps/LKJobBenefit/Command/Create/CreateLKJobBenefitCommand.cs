
namespace GradeX.Application.Features.LKJobBenefit.Commands.Create
{
    public class CreateLKJobBenefitCommand : IRequest<ResponseResult<LKJobBenefitDto>>
    {
        public CreateLKJobBenefitDto Dto { get; set; }
    }
}


