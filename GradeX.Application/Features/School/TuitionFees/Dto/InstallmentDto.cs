

namespace GradeX.Application.Features.School.TuitionFees.Dto
{
    // التاريخ والنسبه لكل دفعه
    public class InstallmentDto
    {
        public DateTime DueDate { get; set; }
        public decimal? Percentage { get; set; }

    }
}
