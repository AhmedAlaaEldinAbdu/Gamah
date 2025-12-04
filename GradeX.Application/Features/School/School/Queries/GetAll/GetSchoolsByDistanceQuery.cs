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

                var allSchools = _unitOfWork.Repository<Domain.Entities.School.School>()
                    .GetAllAsTracking(s => !s.IsDeleted &&
                        s.SchoolStatus == SchoolStatus.Accept &&
                        (!request.AcademicSystemId.HasValue || s.AcademicSystemId == request.AcademicSystemId) &&
                        (!request.SchoolGender.HasValue || s.SchoolGender == request.SchoolGender) &&
                        (request.LKSchoolStageIds == null || !request.LKSchoolStageIds.Any() ||
                         s.SchoolStages.Any(ss => request.LKSchoolStageIds.Contains(ss.LKSchoolStageId))))
                    .ToList();

                var schoolBranchesWithDistance = allSchools
                    .SelectMany(school => school.SchoolBranches
                        .Where(sb => sb.Latitude.HasValue && sb.Longitude.HasValue)
                        .Select(sb => new
                        {
                            School = school,
                            Branch = sb,
                            DistanceKm = CalculateDistance(userLat, userLng, sb.Latitude.Value, sb.Longitude.Value)
                        })
                        .Where(x => x.DistanceKm <= distanceSetting)
                    )
                    .ToList();

                if (!schoolBranchesWithDistance.Any())
                    return ResponseResult<GetAllSchooDistancelResponseDto>.Error("NOT_FOUND");

                //ترتيب الفروع حسب IsNearset
                schoolBranchesWithDistance = request.IsNearset
                    ? schoolBranchesWithDistance.OrderBy(x => x.DistanceKm).ToList()
                    : schoolBranchesWithDistance.OrderByDescending(x => x.DistanceKm).ToList();

                var totalItems = schoolBranchesWithDistance.Count;
                var totalPages = (int)Math.Ceiling(totalItems / (double)request.PageSize);

                var pagedBranches = schoolBranchesWithDistance
                    .Skip((request.PageIndex - 1) * request.PageSize)
                    .Take(request.PageSize)
                    .ToList();

                var result = pagedBranches.Select(x => new Dtos.GetAllSchoolDistaneDto
                {
                    Id = x.School.Id,
                    Name = lang == "en" ? x.School.NameEn : x.School.NameAr,
                    AcademicSystemId = x.School.AcademicSystemId,
                    FoundingDate = x.School.FoundingDate,
                    Description = x.School.Description ?? "",
                    Services = x.School.Services,
                    NumberOfStudents = x.School.NumberOfStudents,
                    NumberOfTeachers = x.School.NumberOfTeachers,
                    IsCurrentSystem = x.School.IsCurrentSystem,

                    LicensesAttachments = x.School.LicensesAttachments.Select(la => new Dtos.GetAllLicensesAttachmentMobileDto
                    {
                        Id = la.Id,
                        FileName = la.AttachmentName ?? la.FileName,
                        FilePath = la.FileUrl,
                        SchoolId = la.SchoolId
                    }).ToList(),

                    ApplicationFeaturesDto = x.School.SchoolApplicationFeatures.Select(af => new Dtos.GetAllApplicationFeaturesMobileDto
                    {
                        Id = af.Id,
                        Name = lang == "en" ? af.LKApplicationFeature.EnglishName : af.LKApplicationFeature.ArabicName,
                        LKApplicationFeatureId = af.LKApplicationFeatureId,
                        SchoolId = af.SchoolId
                    }).ToList(),

                    FinancialData = x.School.FinancialData != null ? new Dtos.GetAllFinancialDataMobileDto
                    {
                        Id = x.School.FinancialData.Id,
                        BankName = x.School.FinancialData.BankName,
                        IBAN = x.School.FinancialData.IBAN,
                        AccountNumber = x.School.FinancialData.AccountNumber,
                        SchoolId = x.School.FinancialData.SchoolId
                    } : null,

                    Email = x.School.Email,
                    WebSite = x.School.WebSite,
                    PhoneNumber = x.School.PhoneNumber,
                    LandlineNumber = x.School.LandlineNumber,
                    CommunicationOfficer = x.School.CommunicationOfficer,
                    SchoolStatus = x.School.SchoolStatus,
                    OtherBranches = x.School.OtherBranches,

                    SchoolBranches = new List<Dtos.GetAllSchoolBranchesMobileDto>
            {
                new Dtos.GetAllSchoolBranchesMobileDto
                {
                    Id = x.Branch.Id,
                    NameBranch = $"{(lang == "en" ? x.School.NameEn : x.School.NameAr)} - {x.Branch.City}",
                    LKCountryId = x.Branch.LKCountryId,
                    City = x.Branch.City,
                    ZipCode = x.Branch.ZipCode,
                    Latitude = x.Branch.Latitude,
                    Longitude = x.Branch.Longitude,
                    DistanceKm = Math.Round(x.DistanceKm, 2),
                    Address = x.Branch.Address ?? "",
                    Neighborhood = x.Branch.Neighborhood,
                    Region = x.Branch.Region,
                    Street = x.Branch.Street,
                    BuildingCount = x.Branch.BuildingCount,
                    buildingNumber = x.Branch.buildingNumber,
                    ClassCount = x.Branch.ClassCount,
                    SchoolSpace = x.Branch.SchoolSpace,
                    SchoolId = x.Branch.SchoolId
                }
            },

                    Facilities = x.School.Facilities.Select(f => new Dtos.GetAllFacilitiesMobileDto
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
                }).ToList();

                var response = new GetAllSchooDistancelResponseDto
                {
                    Items = result,
                    TotalItems = totalItems,
                    TotalPages = totalPages,
                    PageIndex = request.PageIndex,
                    PageSize = request.PageSize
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