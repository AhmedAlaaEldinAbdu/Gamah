using Ardalis.Result;
using GradeX.Domain.Entities.LookUps.City;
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
                    .SchoolDistance;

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
                        var nearestBranch = school.SchoolBranches
                            .Where(sb => sb.Latitude.HasValue && sb.Longitude.HasValue)
                            .Select(sb => CalculateDistance(userLat, userLng, sb.Latitude.Value, sb.Longitude.Value))
                            .DefaultIfEmpty(double.MaxValue)
                            .Min();

                        return new
                        {
                            School = school,
                            DistanceKm = nearestBranch
                        };
                    })
                    .Where(x => x.DistanceKm <= distanceSetting)
                    .ToList();

                nearbySchools = request.IsNearset
                    ? nearbySchools.OrderBy(x => x.DistanceKm).ToList()
                    : nearbySchools.OrderByDescending(x => x.DistanceKm).ToList();

                var result = nearbySchools.Select(s => s.School)
                    .Select(school => new Dtos.GetAllSchoolDistaneDto
                    {
                        Id = school.Id,
                        Name = lang == "en" ? school.NameEn: school.NameAr,
                        AcademicSystemId = school.AcademicSystemId,
                        FoundingDate = school.FoundingDate,
                        Description = school.Description ?? "",
                        Services = school.Services,
                        NumberOfStudents = school.NumberOfStudents,
                        NumberOfTeachers = school.NumberOfTeachers,
                        IsCurrentSystem = school.IsCurrentSystem,
                        LicensesAttachments = school.LicensesAttachments.Select(la => new Dtos.GetAllLicensesAttachmentMobileDto
                        {
                            Id = la.Id,
                            FileName = la.AttachmentName ?? la.FileName,
                            FilePath = la.FileUrl,
                            SchoolId = la.SchoolId
                        }).ToList(),
                        ApplicationFeaturesDto = school.SchoolApplicationFeatures.Select(af => new Dtos.GetAllApplicationFeaturesMobileDto
                        {
                            Id = af.Id,
                            Name = lang == "en" ? af.LKApplicationFeature.EnglishName : af.LKApplicationFeature.ArabicName,
                            LKApplicationFeatureId = af.LKApplicationFeatureId,
                            SchoolId = af.SchoolId
                        }).ToList(),
                        FinancialData = school.FinancialData != null ? new Dtos.GetAllFinancialDataMobileDto
                        {
                            Id = school.FinancialData.Id,
                            BankName = school.FinancialData.BankName,
                            IBAN = school.FinancialData.IBAN,
                            AccountNumber = school.FinancialData.AccountNumber,
                            SchoolId = school.FinancialData.SchoolId
                        } : null,
                        Email = school.Email,
                        WebSite = school.WebSite,
                        PhoneNumber = school.PhoneNumber,
                        LandlineNumber = school.LandlineNumber,
                        CommunicationOfficer = school.CommunicationOfficer,
                        SchoolStatus = school.SchoolStatus,
                        OtherBranches = school.OtherBranches,
                        SchoolBranches = school.SchoolBranches.Select(sb => new Dtos.GetAllSchoolBranchesMobileDto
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
                        }).ToList(),
                        Facilities = school.Facilities.Select(f => new Dtos.GetAllFacilitiesMobileDto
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

                if (result == null || !result.Any())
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
        }
    }
}
