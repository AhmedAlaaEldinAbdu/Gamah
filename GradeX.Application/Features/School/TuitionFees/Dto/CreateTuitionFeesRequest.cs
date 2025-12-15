
using GradeX.Domain.Entities.School;

namespace GradeX.Application.Features.School.TuitionFees.Dto
{
    public class CreateTuitionFeesRequest
    {
        public Guid SchoolBrancheId { get; set; }

        // المصروفات الدراسية الأساسية
        public decimal TuitionAmount { get; set; }
     //   public Guid LKSchoolStageId { get; set; }

        // خطط التقسيط
        public  List<InstallmentPlanDto>? InstallmentPlansDto { get; set; }
        public Guid GradeId { get; set; }
        // Services & Activities Relations
        public List<TuitionFeesServiceDto>? TuitionFeesServicesDto { get; set; }  
        public List<TuitionFeesPaidServiceDto>? TuitionFeesPaidServicesDto { get; set; } 

        // طرق الدقع 
        public List<Guid>? PaymentMethodIds { get; set; }
    }
}
