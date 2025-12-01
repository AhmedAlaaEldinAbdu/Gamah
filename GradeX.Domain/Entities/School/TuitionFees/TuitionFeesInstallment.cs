

namespace GradeX.Domain.Entities.School
{
    public class TuitionFeesInstallment : BaseAuditableEntity
    {
        // القسط 
            public DateTime DueDate { get; set; }
            public decimal Percentage { get; set; }

            public Guid TuitionFeesId { get; set; }
            public virtual TuitionFees TuitionFees { get; set; }
        
    }
}
