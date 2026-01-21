namespace GradeX.Application.Features.School.School.Queries.GetById
{
    public class GetSchoolByIdQuery : IRequest<Ardalis.Result.Result<GetAllSchoolDto>>
    {
        public Guid Id { get; set; }
    }

    public class GetSchoolByIdQueryHandler(IUnitOfWork _unitOfWork)
        : IRequestHandler<GetSchoolByIdQuery, Ardalis.Result.Result<GetAllSchoolDto>>
    {
        public async Task<Ardalis.Result.Result<GetAllSchoolDto>> Handle(GetSchoolByIdQuery request, CancellationToken cancellationToken)
        {
            var school = await _unitOfWork.Repository<Domain.Entities.School.School>()
                .GetAllNoTracking()
                .FirstOrDefaultAsync(s => s.Id == request.Id, cancellationToken);

            if (school == null)
                return Ardalis.Result.Result.NotFound("SCHOOL_NOT_FOUND");

            var dto = new GetAllSchoolDto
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
                    CodeSchoolCity = sb.CodeSchoolCity ?? "",
                    ZipCode = sb.ZipCode,
                    Latitude = sb.Latitude ?? null,
                    Longitude = sb.Longitude ?? null,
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
            };

            return Ardalis.Result.Result.Success(dto, "RETRIEVED_SUCCESSFULLY");
        }
    }
}
