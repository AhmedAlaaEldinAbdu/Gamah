using GradeX.Application.Features.School.Invoice.Query.GetItemsByStudentId;

public class GetItemsByStudentIdResponse : PaginationResultDto
{
    public List<GetItemsByStudentIdDto> Items { get; set; } = new();

    // للعرض فقط
    public decimal OfferAmount { get; set; }
    public decimal OfferPercentage { get; set; }
}