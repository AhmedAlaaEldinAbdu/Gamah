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

        var item = _unitOfWork.Repository<StudentApplication>()
            .GetAllAsTracking(
                x => x.StudentId == request.Request.StudentId &&
                     x.Status == StudentApplicationStatus.Accept,
                request.Request.PageNumber,
                request.Request.PageSize,
                ref pagination)
            .FirstOrDefault();
        var response = new GetItemsByStudentIdResponse()
        {
            PageIndex = pagination.PageIndex,
            PageSize = pagination.PageSize,
            TotalItems = pagination.TotalItems,
            TotalPages = pagination.TotalPages,
        };

            var dto = new List<GetPaidServiceByStudentIdDto>();

        decimal subTotal = 0;

        // 🟢 كل الـ offers
        var offers = item
            .StudentApplicationOffers
            .Select(x => x.Offer)
            .Where(o => o.IsActive)
            .ToList();

        // 🟢 مجموع Amount
        decimal offerAmount = offers
            .Where(o => o.OfferType == OfferType.Amount)
            .Sum(o => o.Amount ?? 0);

        // 🟢 مجموع Percentage
        decimal offerPercentage = offers
            .Where(o => o.OfferType == OfferType.Percentage)
            .Sum(o => o.Percentage ?? 0);


        // ✅ المصروفات

        response.TuitionFeesId = item.TuitionFeesId;
        response.TuitionFeesNameAr = item.TuitionFees.Grade.NameAr;
        response.TuitionFeesNameAr = item.TuitionFees.Grade.NameEn;
        response.TuitionFeesAmount = item.TuitionFees.TuitionAmount;


        subTotal += item.TuitionFees.TuitionAmount;
        // ✅ الخدمات

        var paidServices = item.StudentAspplicationPaidService.Select(s =>
        {
            var amount = s.TuitionFeesPaidService.Amount;

            subTotal += amount;

            return new GetPaidServiceByStudentIdDto()
            {
                Id = s.Id,
                NameEn = s.TuitionFeesPaidService.NameEn,
                NameAr = s.TuitionFeesPaidService.NameAr,
                Amount = amount
            };
        }).ToList();

        if (paidServices.Any())
            dto.AddRange(paidServices);

        // 🟢 حساب الخصم الفعلي
        decimal totalDiscount = 0;

        // Amount
        totalDiscount += offerAmount;

        // Percentage
        totalDiscount += (subTotal * offerPercentage) / 100;

        // 🟢 الصافي
        decimal netTotal = subTotal - totalDiscount;
        var paymentMethod = item.lKPaymentMethodId;
        var instalmentPlan = item.InstallmentPlanId;
        #region map response

        response.Items = dto;
        response.OfferAmount = offerAmount;
        response.OfferPercentage = offerPercentage;
        response.TotalDiscount = totalDiscount;

        response.SubTotal = subTotal;
        response.NetTotal = netTotal;
        response.InstallmentPlanId = instalmentPlan;
        response.lKPaymentMethodId = paymentMethod;
        #endregion
        return ResponseResult<GetItemsByStudentIdResponse>
            .Success(response, _localizer["RETRIVED_SUCCESSFULLY"]);
    }
}