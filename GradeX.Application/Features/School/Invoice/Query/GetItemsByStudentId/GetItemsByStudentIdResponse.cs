using GradeX.Application.Features.School.Invoice.Query.GetItemsByStudentId;

public class GetItemsByStudentIdResponse : PaginationResultDto
{
    public Guid? ApplicationId { get; set; }
    public Guid TuitionFeesId { get; set; }
    public string? TuitionFeesNameAr { get; set; }
    public string? TuitionFeesNameEn { get; set; }
    public decimal? TuitionFeesAmount { get; set; }
    public List<GetPaidServiceByStudentIdDto> Items { get; set; } = new();
    public Guid? lKPaymentMethodId { get; set; }
    public Guid? InstallmentPlanId { get; set; }
    // مجموع الخصومات الثابتة
    public decimal OfferAmount { get; set; }

    // مجموع النسب
    public decimal OfferPercentage { get; set; }

    // الخصم الفعلي بالجنيه
    public decimal TotalDiscount { get; set; }

    // إجمالي قبل الخصم
    public decimal SubTotal { get; set; }

    // الإجمالي بعد الخصم
    public decimal NetTotal { get; set; }
    public DateTime? DueDate { get; set; } // تاريخ الاستحقاق

}