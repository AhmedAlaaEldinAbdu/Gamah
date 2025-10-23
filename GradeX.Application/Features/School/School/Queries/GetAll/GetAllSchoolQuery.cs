using Ardalis.Result;
using GradeX.Domain.Enums;

namespace GradeX.Application.Features.School.School.Queries.GetAll
{
    public class GetAllSchoolQuery : IRequest<Result<GetAllSchoolResponseDto>>
    {
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public List<SchoolStatus>? SchoolStatuses { get; set; } // حالة المدرسة
        public string? SearchTerm { get; set; }
        public Guid? AcademicSystemId { get; set; }
        public Guid? LKCountryId { get; set; } // الدولة
        public string? Region { get; set; } // المنطقة
        public string? Neighborhood { get; set; } // الحي
    }
    public class GetAllSchoolQueryHandler(IUnitOfWork _unitOfWork)
        : IRequestHandler<GetAllSchoolQuery, Result<GetAllSchoolResponseDto>>
    {
        public async Task<Result<GetAllSchoolResponseDto>> Handle(GetAllSchoolQuery request, CancellationToken cancellationToken)
        {
            var pagination = new PaginationResultDto();

            var schoolsQuery = _unitOfWork.Repository<Domain.Entities.School.School>()
                .GetAllAsTracking(s => !s.IsDeleted &&
                (string.IsNullOrWhiteSpace(request.SearchTerm) || s.Name.Contains(request.SearchTerm)) &&
                (!request.AcademicSystemId.HasValue || s.AcademicSystemId == request.AcademicSystemId) &&
                (!request.LKCountryId.HasValue || s.SchoolBranches.Any(sb => sb.LKCountryId == request.LKCountryId)) &&
                (string.IsNullOrWhiteSpace(request.Region) || s.SchoolBranches.Any(sb => sb.Region == request.Region)) &&
                (string.IsNullOrWhiteSpace(request.Neighborhood) || s.SchoolBranches.Any(sb => sb.Neighborhood == request.Neighborhood)),
                request.PageIndex, request.PageSize, ref pagination);

            if (request.SchoolStatuses != null && request.SchoolStatuses.Any())
            {
                schoolsQuery = schoolsQuery.Where(s =>
                    request.SchoolStatuses.Contains(SchoolStatus.Deleted) && s.IsDeleted || // لو اختار المدارس المحذوفة
                    request.SchoolStatuses.Contains(s.SchoolStatus) && s.SchoolStatus != SchoolStatus.Deleted);
            }
            else
            {
                schoolsQuery = schoolsQuery.Where(s => !s.IsDeleted);
            }

            var schools = await schoolsQuery
                .Select(school => new Dtos.GetAllSchoolDto
                {
                    Id = school.Id,
                    Name = school.Name,
                    AcademicSystemId = school.AcademicSystemId,
                    FoundingDate = school.FoundingDate,
                    Description = school.Description ?? "",
                    Services = school.Services,
                    NumberOfStudents = school.NumberOfStudents,
                    NumberOfTeachers = school.NumberOfTeachers,
                    IsCurrentSystem = school.IsCurrentSystem,
                    LKSchoolStageId = school.SchoolStages.FirstOrDefault() != null ? school.SchoolStages.FirstOrDefault()!.LKSchoolStageId : null,
                    LKSchoolStageNameAr = school.SchoolStages.FirstOrDefault() != null ? school.SchoolStages.FirstOrDefault()!.LKSchoolStage.ArabicName : "",
                    LKSchoolStageNameEn = school.SchoolStages.FirstOrDefault() != null ? school.SchoolStages.FirstOrDefault()!.LKSchoolStage.EnglishName : "",
                    LicensesAttachments = school.LicensesAttachments.Select(la => new Dtos.GetAllLicensesAttachmentDto
                    {
                        Id = la.Id,
                        FileName = la.AttachmentName ?? la.FileName,
                        FilePath = la.FileUrl,
                        SchoolId = la.SchoolId
                    }).ToList(),
                    ApplicationFeaturesDto = school.SchoolApplicationFeatures.Select(af => new Dtos.GetAllApplicationFeaturesDto
                    {
                        Id = af.Id,
                        NameAr = af.LKApplicationFeature.ArabicName ?? "",
                        NameEn = af.LKApplicationFeature.EnglishName ?? "",
                        LKApplicationFeatureId = af.LKApplicationFeatureId,
                        SchoolId = af.SchoolId
                    }).ToList(),
                    FinancialData = school.FinancialData != null ? new Dtos.GetAllFinancialDataDto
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
                    SchoolBranches = school.SchoolBranches.Select(sb => new Dtos.GetAllSchoolBranchesDto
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
                    Facilities = school.Facilities.Select(f => new Dtos.GetAllFacilitiesDto
                    {
                        Id = f.Id,
                        ArabicName = f.ArabicName ?? "",
                        EnglishName = f.EnglishName ?? "",
                        Description = f.Description ?? "",
                        ImageUrl = f.ImageUrl ?? "",
                        SchoolId = f.SchoolId.Value,
                        LicensesAttachmentsFacilities = f.LicensesAttachmentsFacilities.Select(laf => new Dtos.GetAllLicensesAttachmentFacilitiesDto
                        {
                            Id = laf.Id,
                            AttachmentName = laf.AttachmentName ?? laf.FileName,
                            AttachmentFile = laf.FileUrl,
                            LKFacilitiesId = laf.LKFacilitieId
                        }).ToList()
                    }).ToList()
                })
                .ToListAsync(cancellationToken);

            if (schools == null || !schools.Any())
                return Result.NotFound("NOT_FOUND");

            var response = new GetAllSchoolResponseDto
            {
                Items = schools,
                TotalItems = pagination.TotalItems,
                TotalPages = pagination.TotalPages,
                PageIndex = pagination.PageIndex,
                PageSize = pagination.PageSize
            };

            return Result.Success(response, "RETRIEVED_SUCCESSFULLY");
        }
    }
}