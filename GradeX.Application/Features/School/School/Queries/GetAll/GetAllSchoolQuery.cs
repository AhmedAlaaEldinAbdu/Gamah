using Ardalis.Result;

namespace GradeX.Application.Features.School.School.Queries.GetAll
{
    public class GetAllSchoolQuery : IRequest<Result<GetAllSchoolResponseDto>>
    {
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public List<SchoolStatus>? SchoolStatuses { get; set; }
        public string? SearchTerm { get; set; }
        public Guid? AcademicSystemId { get; set; }
        public Guid? LKCountryId { get; set; }
        public string? Region { get; set; }
        public string? Neighborhood { get; set; }
    }

    public class GetAllSchoolQueryHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<GetAllSchoolQuery, Result<GetAllSchoolResponseDto>>
    {
        public async Task<Result<GetAllSchoolResponseDto>> Handle(GetAllSchoolQuery request, CancellationToken cancellationToken)
        {
            var repo = _unitOfWork.Repository<Domain.Entities.School.School>();

            var pagination = new PaginationResultDto();

            var query = repo.GetAll(
                s =>
                   !s.IsDeleted &&
                   (string.IsNullOrWhiteSpace(request.SearchTerm)
                       || s.NameAr.Contains(request.SearchTerm)
                       || s.NameEn.Contains(request.SearchTerm)) &&
                   (!request.AcademicSystemId.HasValue
                       || s.AcademicSystemSchools.Any(x => x.AcademicSystemId == request.AcademicSystemId)) &&
                   (!request.LKCountryId.HasValue
                       || s.SchoolBranches.Any(sb => sb.LKCountryId == request.LKCountryId)) &&
                   (string.IsNullOrWhiteSpace(request.Region)
                       || s.SchoolBranches.Any(sb => sb.Region == request.Region)) &&
                   (string.IsNullOrWhiteSpace(request.Neighborhood)
                       || s.SchoolBranches.Any(sb => sb.Neighborhood == request.Neighborhood)) &&
                   (request.SchoolStatuses == null
                       || request.SchoolStatuses.Count == 0
                       || request.SchoolStatuses.Contains(s.SchoolStatus)),

                request.PageIndex,
                request.PageSize,
                ref pagination,
                orderBy: x => x.Created,
                descending: true
            );


            if (request.SchoolStatuses != null && request.SchoolStatuses.Any())
            {
                query = query.Where(s => request.SchoolStatuses.Contains(s.SchoolStatus));
            }

            var totalItems = await query.CountAsync(cancellationToken);
            var totalPages = (int)Math.Ceiling(totalItems / (double)request.PageSize);

            var pagedQuery = query
                .OrderByDescending(s => s.Created)
                .Skip((request.PageIndex - 1) * request.PageSize)
                .Take(request.PageSize);

            var schools = await pagedQuery
                .Select(school => new Dtos.GetAllSchoolDto
                {
                    Id = school.Id,
                    NameAr = school.NameAr,
                    NameEn = school.NameEn,
                    AcademicSystemId = school.AcademicSystemSchools.Select(x => x.AcademicSystemId).FirstOrDefault(),
                    FoundingDate = school.FoundingDate,
                    Description = school.Description ?? "",
                    Services = school.Services,
                    NumberOfStudents = school.NumberOfStudents,
                    NumberOfTeachers = school.NumberOfTeachers,
                    IsCurrentSystem = school.IsCurrentSystem,
                    SchoolGender = school.SchoolGender,
                    SchoolStagesDto = school.SchoolStages.Select(ss => new Dtos.GetAllSchoolStageDto
                    {
                        LKSchoolStageId = ss.LKSchoolStageId,
                        LKSchoolStageNameAr = ss.LKSchoolStage.ArabicName ?? "",
                        LKSchoolStageNameEn = ss.LKSchoolStage.EnglishName ?? ""
                    }).ToList(),
                    LicensesAttachments = school.LicensesAttachments.Select(la => new Dtos.GetAllLicensesAttachmentDto
                    {
                        Id = la.Id,
                        FileName = la.AttachmentName ?? la.FileName,
                        FilePath = la.FileUrl
                    }).ToList(),
                    ApplicationFeaturesDto = school.SchoolApplicationFeatures.Select(af => new Dtos.GetAllApplicationFeaturesDto
                    {
                        Id = af.Id,
                        NameAr = af.LKApplicationFeature.ArabicName ?? "",
                        NameEn = af.LKApplicationFeature.EnglishName ?? "",
                        LKApplicationFeatureId = af.LKApplicationFeatureId
                    }).ToList(),
                    FinancialData = school.FinancialData != null ? new Dtos.GetAllFinancialDataDto
                    {
                        Id = school.FinancialData.Id,
                        BankName = school.FinancialData.BankName,
                        IBAN = school.FinancialData.IBAN,
                        AccountNumber = school.FinancialData.AccountNumber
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
                        CodeSchoolCity = sb.CodeSchoolCity ?? "",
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
                        SchoolImageAttachments = sb.SchoolAttacments.Select(laf => new GetAllSchoolImageAttachmentDto
                        {
                            Id = laf.Id,
                            AttachmentFile = laf.FileUrl
                        }).ToList() ?? new List<GetAllSchoolImageAttachmentDto>(),
                    }).ToList(),
                    Facilities = school.Facilities.Select(f => new Dtos.GetAllFacilitiesDto
                    {
                        Id = f.Id,
                        ArabicName = f.ArabicName ?? "",
                        EnglishName = f.EnglishName ?? "",
                        Description = f.Description ?? "",
                        ImageUrl = f.ImageUrl ?? "",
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
                return Result.NotFound(_localizer["NOT_FOUND"]);

            var response = new GetAllSchoolResponseDto
            {
                Items = schools,
                TotalItems = totalItems,
                TotalPages = totalPages,
                PageIndex = request.PageIndex,
                PageSize = request.PageSize
            };

            return Result.Success(response, _localizer["RETRIEVED_SUCCESSFULLY"]);
        }
    }
}