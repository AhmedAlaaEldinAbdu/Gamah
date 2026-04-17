

namespace GradeX.Application.Features.School.Invoice.Query.GetItemsByStudentId
{
    public class GetPaidServiceByStudentIdDto
    {
        public Guid Id { get; set; }
        public string? NameAr { get; set; }
        public string? NameEn { get; set; }
        public decimal? Amount { get; set; }
    }
}
