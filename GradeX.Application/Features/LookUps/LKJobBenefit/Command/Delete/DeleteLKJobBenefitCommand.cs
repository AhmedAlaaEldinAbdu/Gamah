namespace GradeX.Application.Features.LKJobBenefit.Commands.Delete
{
    public class DeleteLKJobBenefitCommand : IRequest<ResponseResult<Guid>>
    {
        public Guid Id { get; set; }
    }
}