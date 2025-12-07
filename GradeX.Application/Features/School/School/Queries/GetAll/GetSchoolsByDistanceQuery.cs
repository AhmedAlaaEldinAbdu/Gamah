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
        public string? SearchName { get; set; }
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
                    .FirstOrDefault()?.SchoolDistance ?? 0;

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

                var schoolsQuery = _unitOfWork.Repository<Domain.Entities.School.School>()
                    .GetAllAsTracking(s => !s.IsDeleted && s.SchoolStatus == SchoolStatus.Accept);

                if (request.AcademicSystemId.HasValue)
                    schoolsQuery = schoolsQuery.Where(s => s.AcademicSystemId == request.AcademicSystemId.Value);

                if (request.SchoolGender.HasValue)
                    schoolsQuery = schoolsQuery.Where(s => s.SchoolGender == request.SchoolGender.Value);

                if (request.LKSchoolStageIds != null && request.LKSchoolStageIds.Any())
                    schoolsQuery = schoolsQuery.Where(s => s.SchoolStages.Any(ss => request.LKSchoolStageIds.Contains(ss.LKSchoolStageId)));

                var schoolsData = schoolsQuery
                .Select(s => new GetAllSchoolDistaneDto
                {
                    Id = s.Id,
                    Name = lang == "en" ? s.NameEn : s.NameAr,
                    AcademicSystemId = s.AcademicSystemId,
                    FoundingDate = s.FoundingDate,
                    Description = s.Description,
                    Services = s.Services,
                    NumberOfStudents = s.NumberOfStudents,
                    NumberOfTeachers = s.NumberOfTeachers,
                    IsCurrentSystem = s.IsCurrentSystem,
                    Email = s.Email,
                    WebSite = s.WebSite,
                    PhoneNumber = s.PhoneNumber,
                    LandlineNumber = s.LandlineNumber,
                    CommunicationOfficer = s.CommunicationOfficer,
                    SchoolStatus = s.SchoolStatus,
                    SchoolGender = s.SchoolGender,
                    OtherBranches = s.OtherBranches,
                    FinancialData = s.FinancialData != null ? new GetAllFinancialDataMobileDto
                    {
                        Id = s.FinancialData.Id,
                        BankName = s.FinancialData.BankName,
                        IBAN = s.FinancialData.IBAN,
                        AccountNumber = s.FinancialData.AccountNumber,
                        SchoolId = s.Id
                    } : null,
                    SchoolStagesDto = s.SchoolStages.Select(ss => new GetAllSchoolStageMobileDto
                    {
                        LKSchoolStageId = ss.LKSchoolStageId,
                        LKSchoolStageName = lang == "en" ? ss.LKSchoolStage.EnglishName : ss.LKSchoolStage.ArabicName
                    }).ToList(),
                    ApplicationFeaturesDto = s.SchoolApplicationFeatures.Select(af => new GetAllApplicationFeaturesMobileDto
                    {
                        Id = af.Id,
                        Name = lang == "en" ? af.LKApplicationFeature.EnglishName : af.LKApplicationFeature.ArabicName,
                        LKApplicationFeatureId = af.LKApplicationFeatureId,
                        SchoolId = s.Id
                    }).ToList(),
                    LicensesAttachments = s.LicensesAttachments.Select(la => new GetAllLicensesAttachmentMobileDto
                    {
                        Id = la.Id,
                        FileName = la.AttachmentName ?? la.FileName,
                        FilePath = la.FileUrl,
                        SchoolId = s.Id
                    }).ToList(),
                    SchoolBranches = s.SchoolBranches
                        .Where(sb => sb.Latitude.HasValue && sb.Longitude.HasValue)
                        .Select(sb => new GetAllSchoolBranchesMobileDto
                        {
                            Id = sb.Id,
                            NameBranch = $"{(lang == "en" ? s.NameEn : s.NameAr)} - {sb.City}",
                            LKCountryId = sb.LKCountryId,
                            City = sb.City,
                            ZipCode = sb.ZipCode,
                            Latitude = sb.Latitude,
                            Longitude = sb.Longitude,
                            Address = sb.Address,
                            Neighborhood = sb.Neighborhood,
                            Region = sb.Region,
                            Street = sb.Street,
                            BuildingCount = sb.BuildingCount,
                            buildingNumber = sb.buildingNumber,
                            ClassCount = sb.ClassCount,
                            SchoolSpace = sb.SchoolSpace,
                            CodeSchoolCity = sb.CodeSchoolCity,
                            SchoolId = s.Id
                        }).ToList(),
                    Facilities = s.Facilities.Select(f => new GetAllFacilitiesMobileDto
                    {
                        Id = f.Id,
                        Name = lang == "en" ? f.EnglishName : f.ArabicName,
                        Description = f.Description,
                        ImageUrl = f.ImageUrl,
                        SchoolId = s.Id,
                        LicensesAttachmentsFacilities = f.LicensesAttachmentsFacilities.Select(laf => new GetAllLicensesAttachmentFacilitiesMobileDto
                        {
                            Id = laf.Id,
                            AttachmentName = laf.AttachmentName ?? laf.FileName,
                            AttachmentFile = laf.FileUrl,
                            LKFacilitiesId = laf.LKFacilitieId
                        }).ToList()
                    }).ToList()
                })
                .ToList();

                var filteredList = schoolsData
                    .SelectMany(school => school.SchoolBranches.Select(sb => new
                    {
                        School = school,
                        Branch = sb,
                        DistanceKm = CalculateDistance(userLat, userLng, sb.Latitude.Value, sb.Longitude.Value)
                    }))
                    .Where(x => x.DistanceKm <= distanceSetting)
                    .ToList();

                if (!filteredList.Any())
                    return ResponseResult<GetAllSchooDistancelResponseDto>.Error("NOT_FOUND");

                filteredList = request.IsNearset
                    ? filteredList.OrderBy(x => x.DistanceKm).ToList()
                    : filteredList.OrderByDescending(x => x.DistanceKm).ToList();

                if (!string.IsNullOrEmpty(request.SearchName))
                {
                    filteredList = filteredList
                        .Where(x => x.Branch.NameBranch.Contains(request.SearchName, StringComparison.OrdinalIgnoreCase))
                        .ToList();
                }

                var totalItems = filteredList.Count;
                var totalPages = (int)Math.Ceiling(totalItems / (double)request.PageSize);

                var pagedBranches = filteredList
                    .Skip((request.PageIndex - 1) * request.PageSize)
                    .Take(request.PageSize)
                    .ToList();

                var result = pagedBranches.Select(x => new GetAllSchoolDistaneDto
                {
                    Id = x.School.Id,
                    Name = x.School.Name,
                    AcademicSystemId = x.School.AcademicSystemId,
                    FoundingDate = x.School.FoundingDate,
                    Description = x.School.Description ?? "",
                    Services = x.School.Services,
                    NumberOfStudents = x.School.NumberOfStudents,
                    NumberOfTeachers = x.School.NumberOfTeachers,
                    IsCurrentSystem = x.School.IsCurrentSystem,
                    Email = x.School.Email,
                    WebSite = x.School.WebSite,
                    PhoneNumber = x.School.PhoneNumber,
                    LandlineNumber = x.School.LandlineNumber,
                    CommunicationOfficer = x.School.CommunicationOfficer,
                    SchoolStatus = x.School.SchoolStatus,
                    OtherBranches = x.School.OtherBranches,
                    SchoolStagesDto = x.School.SchoolStagesDto,
                    ApplicationFeaturesDto = x.School.ApplicationFeaturesDto,
                    LicensesAttachments = x.School.LicensesAttachments,
                    FinancialData = x.School.FinancialData,
                    Facilities = x.School.Facilities,
                    SchoolBranches = new List<GetAllSchoolBranchesMobileDto>
                    {
                        new GetAllSchoolBranchesMobileDto
                        {
                            Id = x.Branch.Id,
                            NameBranch = x.Branch.NameBranch,
                            LKCountryId = x.Branch.LKCountryId,
                            City = x.Branch.City,
                            ZipCode = x.Branch.ZipCode,
                            Latitude = x.Branch.Latitude,
                            Longitude = x.Branch.Longitude,
                            Address = x.Branch.Address,
                            Neighborhood = x.Branch.Neighborhood,
                            Region = x.Branch.Region,
                            Street = x.Branch.Street,
                            BuildingCount = x.Branch.BuildingCount,
                            buildingNumber = x.Branch.buildingNumber,
                            ClassCount = x.Branch.ClassCount,
                            SchoolSpace = x.Branch.SchoolSpace,
                            CodeSchoolCity = x.Branch.CodeSchoolCity,
                            SchoolId = x.Branch.SchoolId,
                            DistanceKm = x.DistanceKm
                        }
                    }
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

            #region CalculateDistance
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