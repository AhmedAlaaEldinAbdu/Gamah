
namespace GradeX.Application.Features.LKJobBenefit.Commands.Update
{
    public class UpdateLKJobBenefitCommand : IRequest<ResponseResult<LKJobBenefitDto>>
    {
        public Guid Id { get; set; }
        public CreateLKJobBenefitDto Dto { get; set; }

    }
}