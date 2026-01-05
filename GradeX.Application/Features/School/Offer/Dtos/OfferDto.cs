
public class OfferDto
{
    public Guid Id { get; set; }
    public Guid? SchoolBranchId { get; set; }

    public string NameAr { get; set; } = default!;
    public string NameEn { get; set; }

    public OfferType OfferType { get; set; }
    public decimal? Amount { get; set; }
    public decimal? Percentage { get; set; }

    public OfferApplyOn ApplyOn { get; set; } = OfferApplyOn.Both;

    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }

    public bool IsActive { get; set; } = true;

    public bool MatchAllConditions { get; set; } = true;
    public List<OfferConditionDto> Conditions { get; set; } = new List<OfferConditionDto>();

}

public class OfferConditionDto
{
    public Guid Id { get; set; }
    public OfferField Field { get; set; }
    public OfferOperator Operator { get; set; }
    public string Value { get; set; } = default!;
}
