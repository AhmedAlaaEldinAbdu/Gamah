
namespace GradeX.Application.Features.School.TuitionFees.Dto
{
    public class TuitionFeesPaidServiceDto
    {
        public Guid id { get; set; }

        public string NameAr { get; set; }
        public string? NameEn { get; set; }

        public decimal Amount { get; set; }
    }
}
