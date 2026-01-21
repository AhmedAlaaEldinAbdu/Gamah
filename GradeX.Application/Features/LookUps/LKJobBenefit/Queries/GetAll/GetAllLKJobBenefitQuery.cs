
namespace GradeX.Application.Features.LKJobBenefit.Queries.GetAll
{
    public class GetAllLKJobBenefitQuery : IRequest<ResponseResult<GetAllLKJobBenefitDto>>
    {
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}