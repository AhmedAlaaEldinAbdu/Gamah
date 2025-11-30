
namespace GradeX.Application.Features.LKJobBenefit.Queries.GetById
{
    public class GetLKJobBenefitByIdQuery : IRequest<ResponseResult<LKJobBenefitDto>>
    {
        public Guid Id { get; set; }
    }
}