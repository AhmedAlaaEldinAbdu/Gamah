using GradeX.Application.Features.School.Invoice.Query.GetItemsByStudentId;

public class GetItemsByStudentIdHandler(
    IUnitOfWork _unitOfWork,
    IStringLocalizer<SharedResource> _localizer)
    : IRequestHandler<GetItemsByStudentIdQuery, ResponseResult<GetItemsByStudentIdResponse>>
{
    public async Task<ResponseResult<GetItemsByStudentIdResponse>> Handle(
        GetItemsByStudentIdQuery request,
        CancellationToken cancellationToken)
    {
        var pagination = new PaginationResultDto();

        var items = _unitOfWork.Repository<StudentApplication>()
            .GetAllAsTracking(
                x => x.StudentId == request.Request.StudentId &&
                     x.Status == StudentApplicationStatus.Accept,
                request.Request.PageNumber,
                request.Request.PageSize,
                ref pagination)
            .ToList();

        var dto = new List<GetItemsByStudentIdDto>();

        // 🟢 كل الـ offers (للعرض فقط)
        var offers = items
            .SelectMany(x => x.StudentApplicationOffers)
            .Select(x => x.Offer)
            .Where(o => o.IsActive)
            .ToList();

        decimal offerAmount = offers
            .Where(o => o.OfferType == OfferType.Amount)
            .Sum(o => o.Amount ?? 0);

        decimal offerPercentage = offers
            .Where(o => o.OfferType == OfferType.Percentage)
            .Sum(o => o.Percentage ?? 0);

        foreach (var item in items)
        {
            // ✅ المصروفات
            dto.Add(new GetItemsByStudentIdDto()
            {
                Id = item.TuitionFeesId,
                NameAr = item.TuitionFees.Grade.NameAr,
                NameEn = item.TuitionFees.Grade.NameEn,
                Amount = item.TuitionFees.TuitionAmount
            });

            // ✅ الخدمات
            var paidServices = item.StudentAspplicationPaidService
                .Select(s => new GetItemsByStudentIdDto()
                {
                    Id = s.Id,
                    NameEn = s.TuitionFeesPaidService.NameEn,
                    NameAr = s.TuitionFeesPaidService.NameAr,
                    Amount = s.TuitionFeesPaidService.Amount
                })
                .ToList();

            if (paidServices.Any())
                dto.AddRange(paidServices);
        }

        var response = new GetItemsByStudentIdResponse()
        {
            PageIndex = pagination.PageIndex,
            PageSize = pagination.PageSize,
            TotalItems = pagination.TotalItems,
            TotalPages = pagination.TotalPages,

            Items = dto,

            // عرض فقط
            OfferAmount = offerAmount,
            OfferPercentage = offerPercentage
        };

        return ResponseResult<GetItemsByStudentIdResponse>
            .Success(response, _localizer["RETRIVED_SUCCESSFULLY"]);
    }
}