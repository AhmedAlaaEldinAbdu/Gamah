using GradeX.Application.Helpers.UploadHelper;
using GradeX.Domain.Entities.School;
using Microsoft.AspNetCore.Hosting;

namespace GradeX.Application.Features.School.School.Command.CreateSchool
{
    public class CreateSchoolCommand : IRequest<Ardalis.Result.Result<CreateSchoolDto>>
    {
        public CreateSchoolDto createSchoolDto { get; set; } = new();
    }

    public class CreateSchoolCommandHandler(IUnitOfWork _unitOfWork, IWebHostEnvironment _hosting) :
        IRequestHandler<CreateSchoolCommand, Ardalis.Result.Result<CreateSchoolDto>>
    {

        public async Task<Ardalis.Result.Result<CreateSchoolDto>> Handle(CreateSchoolCommand request, CancellationToken cancellationToken)
        {
            try
            {
                if (request == null)
                    return Ardalis.Result.Result.Error("NODATA_PROVIDED");

                var academicSystemExists = await _unitOfWork
                .Repository<Domain.Entities.Education.AcademicSubSystem>()
                .GetAllNoTracking()
                .AnyAsync(x => x.Id == request.createSchoolDto.AcademicSystemId && x.IsDeleted == false);

                if (!academicSystemExists)
                    return Ardalis.Result.Result.Error($"AcademicSystemId '{request.createSchoolDto.AcademicSystemId}' NOT_FOUND");

                var ApplicationFeaturesExists = await _unitOfWork
                    .LKRepository<Domain.Entities.LookUps.LKApplicationFeatures>()
                    .GetAllNoTracking()
                    .AnyAsync(x => x.Id == request.createSchoolDto.ApplicationFeaturesId && x.IsDeleted == false);

                if (!ApplicationFeaturesExists)
                    return Ardalis.Result.Result.Error($"ApplicationFeaturesId '{request.createSchoolDto.ApplicationFeaturesId}' NOT_FOUND");

                var school = new Domain.Entities.School.School
                {
                    Name = request.createSchoolDto.Name,
                    AcademicSystemId = request.createSchoolDto.AcademicSystemId,
                    FoundingDate = request.createSchoolDto.FoundingDate,
                    About = request.createSchoolDto.About,
                    Services = request.createSchoolDto.Services,
                    NumberOfStudents = request.createSchoolDto.NumberOfStudents,
                    NumberOfTeachers = request.createSchoolDto.NumberOfTeachers,
                    IsCurrentSystem = request.createSchoolDto.IsCurrentSystem,
                    LKApplicationFeaturesId = request.createSchoolDto.ApplicationFeaturesId,
                    Email = request.createSchoolDto.Email,
                    WebSite = request.createSchoolDto.WebSite,
                    PhoneNumber = request.createSchoolDto.PhoneNumber,
                    LandlineNumber = request.createSchoolDto.LandlineNumber,
                    CommunicationOfficer = request.createSchoolDto.CommunicationOfficer,
                    Neighborhood = request.createSchoolDto.Neighborhood,
                    Region = request.createSchoolDto.Region,
                    OtherBranches = request.createSchoolDto.OtherBranches
                };

                if (request.createSchoolDto.FinancialData != null)
                {
                    school.FinancialData = new FinancialData
                    {
                        BankName = request.createSchoolDto.FinancialData.BankName,
                        IBAN = request.createSchoolDto.FinancialData.IBAN,
                        AccountNumber = request.createSchoolDto.FinancialData.AccountNumber
                    };
                }

                if (request.createSchoolDto.LicensesAttachments != null && request.createSchoolDto.LicensesAttachments.Any())
                {
                    foreach (var attachment in request.createSchoolDto.LicensesAttachments)
                    {
                        var path = await Upload.UploadFileSmartAsync(
                         attachment.AttachmentFile, _hosting, "Schools/" + Guid.NewGuid() + "LicensesAttachments");

                        if (path == "نوع الملف غير مسموح." || path == "حجم الملف كبير." || path == "الملف فارغ.")
                        {
                            return Ardalis.Result.Result.Error(path);
                        }
                        school.LicensesAttachments.Add(new LicensesAttachment
                        {
                            AttachmentName = attachment.AttachmentName,
                            FileName = attachment.AttachmentFile.FileName,
                            FileUrl = path
                        });
                    }
                }

                if (request.createSchoolDto.Facilities != null && request.createSchoolDto.Facilities.Any())
                {
                    var countryIds = request.createSchoolDto.SchoolBranches.Select(b => b.LKCountryId).Distinct();
                    var countriesExist = await _unitOfWork.LKRepository<Domain.Entities.LookUps.LKCountries>()
                        .GetAllNoTracking()
                        .Where(c => countryIds.Contains(c.Id))
                        .CountAsync(cancellationToken);

                    if (countriesExist != countryIds.Count())
                        return Ardalis.Result.Result.Error("NOT_FOUND");
                    foreach (var facility in request.createSchoolDto.Facilities)
                    {
                        school.Facilities.Add(new Facilities
                        {
                            Name = facility.Name,
                            Description = facility.Description,
                            ImageUrl = facility.ImageUrl
                        });
                    }
                }

                if (request.createSchoolDto.SchoolBranches != null && request.createSchoolDto.SchoolBranches.Any())
                {
                    foreach (var branch in request.createSchoolDto.SchoolBranches)
                    {
                        school.SchoolBranches.Add(new SchoolBranches
                        {
                            LKCountryId = branch.LKCountryId,
                            City = branch.City,
                            Neighborhood = branch.Neighborhood,
                            Region = branch.Region,
                            Street = branch.Street,
                            buildingNumber = branch.buildingNumber,
                            ZipCode = branch.ZipCode,
                            BuildingCount = branch.BuildingCount,
                            ClassCount = branch.ClassCount,
                            SchoolSpace = branch.SchoolSpace,
                            Latitude = branch.Latitude,
                            Longitude = branch.Longitude
                        });
                    }
                }

                await _unitOfWork.Repository<Domain.Entities.School.School>().AddAsync(school);
                await _unitOfWork.SaveChangesAsync();

                return Ardalis.Result.Result.Success(request.createSchoolDto, "ADDED_SUCCESSFULY");
            }
            catch (Exception ex)
            {
                return Ardalis.Result.Result.Error(ex.Message);
            }
        }
    }
}
