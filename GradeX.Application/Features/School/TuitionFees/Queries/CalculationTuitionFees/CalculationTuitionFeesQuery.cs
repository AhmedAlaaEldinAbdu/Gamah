using GradeX.Application.Features.School.TuitionFees.Dto;

namespace GradeX.Application.Features.School.TuitionFees.Queries.CalculationTuitionFees
{
    public class CalculationTuitionFeesQuery : IRequest<ResponseResult<CalculationTuitionFeesResponseDto>>
    {
        public Guid SchoolBranchId { get; set; }
        public Guid GradeId { get;set; }
        public Guid StudentId { get; set; }
        public List<Guid> BookIds { get; set; }
        public List<Guid> PaidServiceIds { get; set; }
        public Guid? PaymentMethodId { get; set; }
        public Guid? InstallmentPlanId { get; set; }




    }
}
