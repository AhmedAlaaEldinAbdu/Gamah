

namespace GradeX.Application.Features.School.TuitionFees.Queries.GetAllInstallment
{
    public class GetAllInstallmentResponse : PaginationResultDto
    {
        public List<GetAllInstallmentDto> GetAllInstallmentDtos { get; set; } = new List<GetAllInstallmentDto>();
    }
    public class GetAllInstallmentDto
    {
        public Guid Id { get; set; }
        public DateTime DueDate { get; set; }
        public decimal Percentage { get; set; }

    }
}
