using GradeX.Application.Features.School.School.Queries.GetByIdMobile;

public class GetSchoolByIdMobileQueryHandler(
    IUnitOfWork _unitOfWork)
    : IRequestHandler<GetSchoolByIdMobileQuery, ResponseResult<GetSchoolByIdMobileDto>>
{
    public async Task<ResponseResult<GetSchoolByIdMobileDto>> Handle(
        GetSchoolByIdMobileQuery request,
        CancellationToken cancellationToken)
    {
        try
        {
            var lang = request.Language?.ToLower() ?? "ar";

            var schoolData = await _unitOfWork
            .Repository<GradeX.Domain.Entities.School.SchoolBranches>()
            .GetAllAsNoTracking(b =>
                b.Id == request.SchoolBranchId &&
                b.School.SchoolStatus == SchoolStatus.Accept)
            .Select(b => new GetSchoolByIdMobileDto
            {
                SchoolBranchId = b.Id,
                NameBranch = lang == "en" ? b.School.NameEn : b.School.NameAr,
                City = b.City,
                CodeSchoolCity = b.CodeSchoolCity,
                Neighborhood = b.Neighborhood,
                Region = b.Region,
                Street = b.Street,
                Email = b.School.Email,
                WebSite = b.School.WebSite,
                PhoneNumber = b.School.PhoneNumber,
                LandlineNumber = b.School.LandlineNumber,

                Facilities = b.School.Facilities
                    .Select(f => new GetAllFacilitiesMobileDto
                    {
                        Id = f.Id,
                        Name = lang == "en" ? f.EnglishName : f.ArabicName,
                        Description = f.Description ?? "",
                        ImageUrl = f.ImageUrl ?? ""
                    }).ToList(),

                TuitionFees = b.TuitionFees
                    .Select(tf => new GetTuitionFeesMobileDto
                    {
                        TuitionFeesId = tf.Id,
                        GradeId = tf.GradeId,
                        GradeName = tf.Grade == null
                            ? null
                            : (lang == "en" ? tf.Grade.NameEn : tf.Grade.NameAr),

                        Services = tf.Services
                            .Select(s => lang == "en" ? s.NameEn : s.NameAr)
                            .Where(s => !string.IsNullOrEmpty(s))
                            .ToList(),

                        PaidServices = tf.PaidServices
                            .Select(ps => new GetTuitionPaidServiceMobileDto
                            {
                                Id = ps.Id,
                                Name = lang == "en" ? ps.NameEn : ps.NameAr,
                                Amount = ps.Amount
                            }).ToList(),

                        InstallmentPlans = tf.InstallmentPlans
                            .Select(ip => new GetInstallmentPlanMobileDto
                            {
                                Id = ip.Id,
                                InstallmentsCount = ip.InstallmentsCount,
                                DistributionType = ip.DistributionType,
                                Installments = ip.Installments
                                    .Select(i => new GetInstallmentMobileDto
                                    {
                                        DueDate = i.DueDate,
                                        Percentage = i.Percentage
                                    }).ToList()
                            }).ToList(),

                        PaymentMethods = tf.TuitionFeesPaymentMethods
                            .Select(pm => new GetTuitionPaymentMethodMobileDto
                            {
                                PaymentMethodId = pm.PaymentMethodId,
                                PaymentMethodName = lang == "en"
                                    ? pm.PaymentMethod.EnglishName
                                    : pm.PaymentMethod.ArabicName,
                                IsAvailable = true
                            }).ToList()
                    }).ToList(),

                Offers = b.Offers
                    .Select(o => new GetOfferMobileDto
                    {
                        Id = o.Id,
                        Name = lang == "en" ? o.NameEn : o.NameAr,
                        OfferType = o.OfferType,
                        DiscountValue = o.Amount ?? 0,
                        IsPercentage = o.Percentage.HasValue,
                        StartDate = o.StartDate,
                        EndDate = o.EndDate
                    }).ToList()
            })
            .FirstOrDefaultAsync(cancellationToken);
            if (schoolData == null)
                return ResponseResult<GetSchoolByIdMobileDto>.Error("NOT_FOUND");

            return ResponseResult<GetSchoolByIdMobileDto>.Success(
                schoolData,
                "RETRIEVED_SUCCESSFULLY");


        }
        catch
        {
            throw;
        }
    }
}
