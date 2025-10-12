using GradeX.Domain.Enums;
using GradeX.Infrastructure.Repostories;

namespace GradeX.Application.Features.School.School.Queries.GetAll
{
    public class GetAllSchoolQuery : IRequest<Ardalis.Result.Result<List<Dtos.GetAllSchoolDto>>>
    {
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public List<SchoolStatus>? SchoolStatuses { get; set; } //حالة المدرسة
    }

    public class GetAllSchoolQueryHandler(IUnitOfWork _unitOfWork)
        : IRequestHandler<GetAllSchoolQuery, Ardalis.Result.Result<List<Dtos.GetAllSchoolDto>>>
    {
        public async Task<Ardalis.Result.Result<List<Dtos.GetAllSchoolDto>>> Handle(GetAllSchoolQuery request, CancellationToken cancellationToken)
        {
            var pagination = new PaginationResultDto();

            var schoolsQuery = _unitOfWork.Repository<Domain.Entities.School.School>()
                .GetAllAsTracking(s => true, request.PageIndex, request.PageSize, ref pagination);

            // ====== Apply status filter ======
            if (request.SchoolStatuses != null && request.SchoolStatuses.Any())
            {
                schoolsQuery = schoolsQuery.Where(s =>
                    request.SchoolStatuses.Contains(SchoolStatus.Deleted) && s.IsDeleted  || // لو اختار المدارس المحذوقة
                    request.SchoolStatuses.Contains(s.SchoolStatus) && s.SchoolStatus != SchoolStatus.Deleted);
            }
            else
            {
                schoolsQuery = schoolsQuery.Where(s => !s.IsDeleted);
            }

            var schools = await schoolsQuery
                .Select(school => new GetAllSchoolDto
                {
                    Id = school.Id,
                    Name = school.Name,
                    AcademicSystemId = school.AcademicSystemId,
                    FoundingDate = school.FoundingDate,
                    About = school.About,
                    Services = school.Services,
                    NumberOfStudents = school.NumberOfStudents,
                    NumberOfTeachers = school.NumberOfTeachers,
                    IsCurrentSystem = school.IsCurrentSystem,
                    LicensesAttachments = school.LicensesAttachments.Select(la => new Dtos.GetAllLicensesAttachmentDto
                    {
                        Id = la.Id,
                        FileName = la.AttachmentName ?? la.FileName,
                        FilePath = la.FileUrl,
                        SchoolId = la.SchoolId
                    }).ToList(),
                    ApplicationFeaturesId = school.LKApplicationFeaturesId,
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
                    Neighborhood = school.Neighborhood,
                    Region = school.Region,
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
                        Name = f.Name ?? "",
                        Description = f.Description ?? "",
                        ImageUrl = f.ImageUrl ?? "",
                        SchoolId = f.SchoolId
                    }).ToList()
                })
                .ToListAsync();

            if (schools == null || !schools.Any())
                return Ardalis.Result.Result.NotFound("NOT_FOUND");

            return Ardalis.Result.Result.Success(schools, "RETRIEVED_SUCCESSFULY");
        }
    }
}
