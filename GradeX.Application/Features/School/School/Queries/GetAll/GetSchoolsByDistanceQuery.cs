using GradeX.Domain.Enums;
using Microsoft.AspNetCore.Identity;

namespace GradeX.Application.Features.School.School.Queries.GetAll
{
    public class GetSchoolsByDistanceQuery
        : IRequest<ResponseResult<GetAllSchooDistancelResponseDto>>
    {
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
        public string? Address { get; set; }
        public Guid? AcademicSystemId { get; set; }
        public SchoolGender? SchoolGender { get; set; }
        public List<Guid>? LKSchoolStageIds { get; set; }
        public bool IsNearset { get; set; } = true;
        public string Language { get; set; } = "ar";


        public class GetSchoolsByDistanceQueryHandler(
            IUnitOfWork _unitOfWork,
            ICurrentUser _currentUser,
            UserManager<Domain.Entities.UserManagement.ApplicationUser> _userManager)
            : IRequestHandler<GetSchoolsByDistanceQuery, ResponseResult<GetAllSchooDistancelResponseDto>>
        {
            public async Task<ResponseResult<GetAllSchooDistancelResponseDto>> Handle(GetSchoolsByDistanceQuery request, CancellationToken cancellationToken)
            {
                var lang = request.Language?.ToLower() ?? "ar";

                var distanceSetting = _unitOfWork.Repository<Domain.Entities.SystemSetting>()
                    .GetAllAsTracking()
                    .FirstOrDefault()
                    ?.SchoolDistance ?? 0;

                double userLat, userLng;

                if (request.Latitude.HasValue && request.Longitude.HasValue)
                {
                    userLat = request.Latitude.Value;
                    userLng = request.Longitude.Value;
                }
                else
                {
                    var userId = _currentUser.Id.ToString();
                    var user = await _userManager.Users
                        .FirstOrDefaultAsync(u => u.Id == userId, cancellationToken);

                    if (user == null || user.Latitude == null || user.Longitude == null)
                        return ResponseResult<GetAllSchooDistancelResponseDto>.Error("USER_LOCATION_NOT_FOUND");

                    userLat = user.Latitude.Value;
                    userLng = user.Longitude.Value;
                }

                var pagination = new PaginationResultDto();

                var schoolsQuery = _unitOfWork.Repository<Domain.Entities.School.School>()
                    .GetAllAsTracking(s => !s.IsDeleted &&
                        s.SchoolStatus == Domain.Enums.SchoolStatus.Accept &&
                        (!request.AcademicSystemId.HasValue || s.AcademicSystemId == request.AcademicSystemId) &&
                        (!request.SchoolGender.HasValue || s.SchoolGender == request.SchoolGender) &&
                        (request.LKSchoolStageIds == null || !request.LKSchoolStageIds.Any() ||
                         s.SchoolStages.Any(ss => request.LKSchoolStageIds.Contains(ss.LKSchoolStageId))),
                        request.PageIndex, request.PageSize, ref pagination);

                var nearbySchools = schoolsQuery
                .AsEnumerable()
                .Select(school =>
                {
                    var branchesWithDistance = school.SchoolBranches
                        .Where(sb => sb.Latitude.HasValue && sb.Longitude.HasValue)
                        .Select(sb => new
                        {
                            Branch = sb,
                            DistanceKm = CalculateDistance(userLat, userLng, sb.Latitude.Value, sb.Longitude.Value)
                        })
                        .ToList();

                    // ناخد بس الفروع اللي ضمن المسافة
                    var branchesWithinDistance = branchesWithDistance
                        .Where(x => x.DistanceKm <= distanceSetting)
                        .ToList();

                    if (!branchesWithinDistance.Any())
                        return null; // مش هنضيف المدرسة لو مفيش فرع ضمن المسافة

                    // ترتيب الفروع داخل المدرسة حسب IsNearset
                    branchesWithinDistance = request.IsNearset
                        ? branchesWithinDistance.OrderBy(x => x.DistanceKm).ToList()
                        : branchesWithinDistance.OrderByDescending(x => x.DistanceKm).ToList();

                    // أقرب أو أبعد فرع نستخدمه لترتيب المدارس
                    var referenceDistance = branchesWithinDistance.First().DistanceKm;

                    return new
                    {
                        School = school,
                        BranchesWithinDistance = branchesWithinDistance.Select(x => x.Branch).ToList(),
                        ReferenceDistance = referenceDistance
                    };
                })
                .Where(x => x != null)
                .OrderBy(x => request.IsNearset ? x.ReferenceDistance : -x.ReferenceDistance)
                .ToList();



                var paginatedSchools = nearbySchools
                    .Skip((request.PageIndex - 1) * request.PageSize)
                    .Take(request.PageSize)
                    .ToList();

                var result = paginatedSchools
                    .Select(s => new Dtos.GetAllSchoolDistaneDto
                    {
                        Id = s.School.Id,
                        Name = lang == "en" ? s.School.NameEn : s.School.NameAr,
                        AcademicSystemId = s.School.AcademicSystemId,
                        FoundingDate = s.School.FoundingDate,
                        Description = s.School.Description ?? "",
                        Services = s.School.Services,
                        NumberOfStudents = s.School.NumberOfStudents,
                        NumberOfTeachers = s.School.NumberOfTeachers,
                        IsCurrentSystem = s.School.IsCurrentSystem,

                        LicensesAttachments = s.School.LicensesAttachments.Select(la => new Dtos.GetAllLicensesAttachmentMobileDto
                        {
                            Id = la.Id,
                            FileName = la.AttachmentName ?? la.FileName,
                            FilePath = la.FileUrl,
                            SchoolId = la.SchoolId
                        }).ToList(),

                        ApplicationFeaturesDto = s.School.SchoolApplicationFeatures.Select(af => new Dtos.GetAllApplicationFeaturesMobileDto
                        {
                            Id = af.Id,
                            Name = lang == "en" ? af.LKApplicationFeature.EnglishName : af.LKApplicationFeature.ArabicName,
                            LKApplicationFeatureId = af.LKApplicationFeatureId,
                            SchoolId = af.SchoolId
                        }).ToList(),

                        FinancialData = s.School.FinancialData != null ? new Dtos.GetAllFinancialDataMobileDto
                        {
                            Id = s.School.FinancialData.Id,
                            BankName = s.School.FinancialData.BankName,
                            IBAN = s.School.FinancialData.IBAN,
                            AccountNumber = s.School.FinancialData.AccountNumber,
                            SchoolId = s.School.FinancialData.SchoolId
                        } : null,

                        Email = s.School.Email,
                        WebSite = s.School.WebSite,
                        PhoneNumber = s.School.PhoneNumber,
                        LandlineNumber = s.School.LandlineNumber,
                        CommunicationOfficer = s.School.CommunicationOfficer,
                        SchoolStatus = s.School.SchoolStatus,
                        OtherBranches = s.School.OtherBranches,

                        SchoolBranches = s.BranchesWithinDistance
                            .Select(sb => new Dtos.GetAllSchoolBranchesMobileDto
                            {
                                Id = sb.Id,
                                LKCountryId = sb.LKCountryId,
                                City = sb.City,
                                ZipCode = sb.ZipCode,
                                Latitude = sb.Latitude,
                                Longitude = sb.Longitude,
                                Address = sb.Address ?? "",
                                Neighborhood = sb.Neighborhood,
                                Region = sb.Region,
                                Street = sb.Street,
                                BuildingCount = sb.BuildingCount,
                                buildingNumber = sb.buildingNumber,
                                ClassCount = sb.ClassCount,
                                SchoolSpace = sb.SchoolSpace,
                                SchoolId = sb.SchoolId
                            })
                            .ToList(),

                        Facilities = s.School.Facilities.Select(f => new Dtos.GetAllFacilitiesMobileDto
                        {
                            Id = f.Id,
                            Name = lang == "en" ? f.EnglishName : f.ArabicName,
                            Description = f.Description ?? "",
                            ImageUrl = f.ImageUrl ?? "",
                            SchoolId = f.SchoolId.Value,
                            LicensesAttachmentsFacilities = f.LicensesAttachmentsFacilities.Select(laf => new Dtos.GetAllLicensesAttachmentFacilitiesMobileDto
                            {
                                Id = laf.Id,
                                AttachmentName = laf.AttachmentName ?? laf.FileName,
                                AttachmentFile = laf.FileUrl,
                                LKFacilitiesId = laf.LKFacilitieId
                            }).ToList()
                        }).ToList()
                    })
                    .ToList();

                if (!result.Any())
                    return ResponseResult<GetAllSchooDistancelResponseDto>.Error("NOT_FOUND");

                var response = new GetAllSchooDistancelResponseDto
                {
                    Items = result,
                    TotalItems = pagination.TotalItems,
                    TotalPages = pagination.TotalPages,
                    PageIndex = pagination.PageIndex,
                    PageSize = pagination.PageSize
                };

                return ResponseResult<GetAllSchooDistancelResponseDto>.Success(response, "RETRIEVED_SUCCESSFULLY");
            }

            #region CalculateDistance Method
            private static double CalculateDistance(double lat1, double lon1, double lat2, double lon2)
            {
                const double R = 6371;
                var latRad = ToRadians(lat2 - lat1);
                var lonRad = ToRadians(lon2 - lon1);

                var a = Math.Sin(latRad / 2) * Math.Sin(latRad / 2) +
                        Math.Cos(ToRadians(lat1)) * Math.Cos(ToRadians(lat2)) *
                        Math.Sin(lonRad / 2) * Math.Sin(lonRad / 2);

                var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
                return R * c;
            }
            private static double ToRadians(double angle) => Math.PI * angle / 180.0;
            #endregion
        }
    }
}