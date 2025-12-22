using GradeX.Application.Features.School.School.Queries.GetByIdMobile;
using Microsoft.AspNetCore.Identity;

public class GetSchoolByIdMobileQueryHandler(
    IUnitOfWork _unitOfWork,
    ICurrentUser _currentUser,
    UserManager<GradeX.Domain.Entities.UserManagement.ApplicationUser> _userManager)
    : IRequestHandler<GetSchoolByIdMobileQuery, ResponseResult<GetSchoolByIdMobileDto>>
{
    public async Task<ResponseResult<GetSchoolByIdMobileDto>> Handle(
        GetSchoolByIdMobileQuery request,
        CancellationToken cancellationToken)
    {
        try
        {
            var lang = request.Language?.ToLower() ?? "ar";

            #region User Location
            double? userLat = null;
            double? userLng = null;

            var user = await _userManager.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(
                    x => x.Id == _currentUser.Id.ToString(),
                    cancellationToken);

            if (user?.Latitude != null && user?.Longitude != null)
            {
                userLat = user.Latitude.Value;
                userLng = user.Longitude.Value;
            }
            #endregion

            var schoolBranch = await _unitOfWork
                .Repository<GradeX.Domain.Entities.School.SchoolBranches>()
                .GetAllAsNoTracking(b =>
                    b.Id == request.SchoolBranchId &&
                    b.School.SchoolStatus == SchoolStatus.Accept)
                .FirstOrDefaultAsync(cancellationToken);

            if (schoolBranch == null)
                return ResponseResult<GetSchoolByIdMobileDto>.Error("NOT_FOUND");

            var activeOffer = schoolBranch.Offers
                .Where(o => o.StartDate <= DateTime.UtcNow &&
                            o.EndDate >= DateTime.UtcNow &&
                            o.IsActive)
                .OrderByDescending(o => o.Amount)
                .FirstOrDefault();

            var schoolData = new GetSchoolByIdMobileDto
            {
                SchoolBranchId = schoolBranch.Id,
                NameBranch = lang == "en" ? schoolBranch.School.NameEn : schoolBranch.School.NameAr,
                City = schoolBranch.City,
                CodeSchoolCity = schoolBranch.CodeSchoolCity,
                Neighborhood = schoolBranch.Neighborhood,
                Region = schoolBranch.Region,
                Street = schoolBranch.Street,
                Latitude = schoolBranch.Latitude,
                Longitude = schoolBranch.Longitude,
                Address = schoolBranch.Address,
                Email = schoolBranch.School.Email,
                WebSite = schoolBranch.School.WebSite,
                PhoneNumber = schoolBranch.School.PhoneNumber,
                LandlineNumber = schoolBranch.School.LandlineNumber,
                SchoolStages = schoolBranch.School.SchoolStages
                    .Select(s => new GetAllSchoolStageMobileDto
                    {
                        LKSchoolStageId = s.LKSchoolStageId,
                        LKSchoolStageName = lang == "en" ? s.LKSchoolStage.EnglishName : s.LKSchoolStage.ArabicName
                    }).ToList(),
                Teachers = schoolBranch.Teachers
                    .Select(t => new GetAllTeacherMobileDto
                    {
                        Id = t.Id,
                        UserId = t.UserId,
                        FullName = t.User.FullName ?? "",
                        PictureProfilePath = t.PictureProfilePath ?? "",
                        LKTeacherLevel = t.LKTeacherLevel == null ? null : new GetAllLkTeacherLevelMobileDto
                        {
                            Id = t.LKTeacherLevel.Id,
                            Name = lang == "en" ? t.LKTeacherLevel.EnglishName : t.LKTeacherLevel.ArabicName
                        },
                        LKAdministrativePosition = t.LKAdministrativePosition == null ? null : new GetAllLKAdminstrativeMobileDto
                        {
                            Id = t.LKAdministrativePosition.Id,
                            Name = lang == "en" ? t.LKAdministrativePosition.EnglishName : t.LKAdministrativePosition.ArabicName
                        }
                    }).ToList(),
                Facilities = schoolBranch.School.Facilities
                    .Select(f => new GetAllFacilitiesMobileDto
                    {
                        Id = f.Id,
                        Name = lang == "en" ? f.EnglishName : f.ArabicName,
                        Description = f.Description ?? "",
                        ImageUrl = f.ImageUrl ?? ""
                    }).ToList(),
                TuitionFees = schoolBranch.TuitionFees
                    .Select(tf =>
                    {
                        var tuitionAmount = tf.TuitionAmount;
                        decimal discountValue = 0;
                        if (activeOffer != null)
                        {
                            if (activeOffer.Percentage.HasValue)
                                discountValue = tuitionAmount * (activeOffer.Percentage.Value / 100);
                            else if (activeOffer.Amount.HasValue)
                                discountValue = activeOffer.Amount.Value;
                        }
                        var finalAmount = Math.Max(0, tuitionAmount - discountValue);

                        return new GetTuitionFeesMobileDto
                        {
                            TuitionFeesId = tf.Id,
                            Services = tf.Services
                                .Select(s => lang == "en" ? s.NameEn : s.NameAr)
                                .Where(s => !string.IsNullOrEmpty(s))
                                .ToList(),
                            GradeId = tf.GradeId,
                            GradeName = tf.Grade == null ? null : (lang == "en" ? tf.Grade.NameEn : tf.Grade.NameAr),
                            TuitionAmount = tuitionAmount,
                            DiscountValueApplied = discountValue,
                            TuitionAmountAfterDiscount = finalAmount,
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
                                    PaymentMethodName = lang == "en" ? pm.PaymentMethod.EnglishName : pm.PaymentMethod.ArabicName,
                                    IsAvailable = true
                                }).ToList()
                        };
                    }).ToList(),
                Offers = schoolBranch.Offers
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
            };

            if (userLat.HasValue &&
                userLng.HasValue &&
                schoolData.Latitude.HasValue &&
                schoolData.Longitude.HasValue)
            {
                schoolData.DictanceKm = CalculateDistance(
                    userLat.Value,
                    userLng.Value,
                    schoolData.Latitude.Value,
                    schoolData.Longitude.Value);
            }

            return ResponseResult<GetSchoolByIdMobileDto>.Success(
                schoolData,
                "RETRIEVED_SUCCESSFULLY");
        }
        catch
        {
            throw;
        }
    }

    #region Distance Calculation
    private static double CalculateDistance(double lat1, double lon1, double lat2, double lon2)
    {
        const double R = 6371;
        var dLat = ToRadians(lat2 - lat1);
        var dLon = ToRadians(lon2 - lon1);

        var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                Math.Cos(ToRadians(lat1)) * Math.Cos(ToRadians(lat2)) *
                Math.Sin(dLon / 2) * Math.Sin(dLon / 2);

        var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
        return R * c;
    }

    private static double ToRadians(double angle) => Math.PI * angle / 180.0;
    #endregion
}
