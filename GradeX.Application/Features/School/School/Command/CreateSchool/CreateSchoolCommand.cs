using GradeX.Application.Helpers.UploadHelper;
using GradeX.Domain.Entities.LookUps;
using GradeX.Domain.Entities.School;
using Microsoft.AspNetCore.Hosting;

namespace GradeX.Application.Features.School.School.Command.CreateSchool
{
    public class CreateSchoolCommand : IRequest<Ardalis.Result.Result<SchoolDto>>
    {
        public SchoolDto createSchoolDto { get; set; } = new();
    }

    public class CreateSchoolCommandHandler(IUnitOfWork _unitOfWork, IWebHostEnvironment _hosting) :
        IRequestHandler<CreateSchoolCommand, Ardalis.Result.Result<SchoolDto>>
    {

        public async Task<Ardalis.Result.Result<SchoolDto>> Handle(CreateSchoolCommand request, CancellationToken cancellationToken)
        {
            try
            {
                if (request == null)
                    return Ardalis.Result.Result.Error("NODATA_PROVIDED");

                var school = new Domain.Entities.School.School
                {
                    Name = request.createSchoolDto.Name,
                    AcademicSystemId = request.createSchoolDto.AcademicSystemId,
                    FoundingDate = request.createSchoolDto.FoundingDate,
                    Description = request.createSchoolDto.Description,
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
                    OtherBranches = request.createSchoolDto.OtherBranches,
                    SchoolStatus = request.createSchoolDto.SchoolStatus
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
                    foreach (var facilityDto in request.createSchoolDto.Facilities)
                    {
                        // رفع الصورة لو موجودة
                        var imagePath = facilityDto.ImageUrl != null
                            ? await Upload.UploadImage(facilityDto.ImageUrl, _hosting, $"Facilities/{facilityDto.ImageUrl.FileName}/Images")
                            : null;

                        LKFacilities facilityToAdd = null;

                        if (facilityDto.Id != null)
                        {
                            // نحاول نجيب المرفق الموجود
                            var existingFacility = await _unitOfWork.LKRepository<LKFacilities>()
                                .GetByIdAsync(facilityDto.Id.Value);

                            if (existingFacility != null)
                            {
                                // نعمل نسخة جديدة منه (علشان ما نعدلش الأصل في قاعدة البيانات)
                                facilityToAdd = new LKFacilities
                                {
                                    ArabicName = facilityDto.ArabicName ?? existingFacility.ArabicName,
                                    EnglishName = facilityDto.EnglishName ?? existingFacility.EnglishName,
                                    Description = facilityDto.Description ?? existingFacility.Description,
                                    ImageUrl = imagePath ?? existingFacility.ImageUrl
                                };
                            }
                            else
                            {
                                // لو الـ Id مش موجود فعلًا في قاعدة البيانات → نضيف جديد
                                facilityToAdd = new LKFacilities
                                {
                                    ArabicName = facilityDto.ArabicName,
                                    EnglishName = facilityDto.EnglishName,
                                    Description = facilityDto.Description,
                                    ImageUrl = imagePath
                                };
                            }
                        }
                        else
                        {
                            // مرفق جديد خالص
                            facilityToAdd = new LKFacilities
                            {
                                ArabicName = facilityDto.ArabicName,
                                EnglishName = facilityDto.EnglishName,
                                Description = facilityDto.Description,
                                ImageUrl = imagePath
                            };
                        }

                        // ربط المرفق الجديد بالمدرسة (صف جديد)
                        school.Facilities.Add(facilityToAdd);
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
                await _unitOfWork.CommitAsync();

                var resultDtos = new SchoolDto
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
                    ApplicationFeaturesId = school.LKApplicationFeaturesId,
                    Email = school.Email,
                    WebSite = school.WebSite,
                    PhoneNumber = school.PhoneNumber,
                    LandlineNumber = school.LandlineNumber,
                    CommunicationOfficer = school.CommunicationOfficer,
                    Neighborhood = school.Neighborhood,
                    Region = school.Region,
                    SchoolStatus = school.SchoolStatus,
                    OtherBranches = school.OtherBranches,
                    FinancialData = school.FinancialData != null ? new FinancialDataDto
                    {
                        BankName = school.FinancialData.BankName,
                        IBAN = school.FinancialData.IBAN,
                        AccountNumber = school.FinancialData.AccountNumber,
                        SchoolId = school.FinancialData.SchoolId
                    } : null,
                    Facilities = school.Facilities != null && school.Facilities.Any() ? school.Facilities.Select(f => new FacilitiesDto
                    {
                        ArabicName = f.ArabicName,
                        EnglishName = f.EnglishName,
                        Description = f.Description,
                        ImageUrl = null,
                        SchoolId = f.SchoolId.Value
                    }).ToList() : new List<FacilitiesDto>(),
                    LicensesAttachments = school.LicensesAttachments != null && school.LicensesAttachments.Any() ? school.LicensesAttachments.Select(a => new LicensesAttachmentDto
                    {
                        FileName = a.AttachmentName ?? a.FileName,
                        FilePath = a.FileUrl,
                        SchoolId = a.SchoolId
                    }).ToList() : new List<LicensesAttachmentDto>(),
                    SchoolBranches = school.SchoolBranches != null && school.SchoolBranches.Any() ? school.SchoolBranches.Select(b => new SchoolBranchesDto
                    {
                        LKCountryId = b.LKCountryId,
                        City = b.City,
                        Neighborhood = b.Neighborhood,
                        Region = b.Region,
                        Street = b.Street,
                        buildingNumber = b.buildingNumber,
                        ZipCode = b.ZipCode,
                        BuildingCount = b.BuildingCount,
                        ClassCount = b.ClassCount,
                        SchoolSpace = b.SchoolSpace,
                        Latitude = b.Latitude ?? null,
                        Longitude = b.Longitude ?? null,
                        Address = b.Address ?? "",
                        SchoolId = b.SchoolId
                    }).ToList() : new List<SchoolBranchesDto>()
                };


                return Ardalis.Result.Result.Success(resultDtos, "ADDED_SUCCESSFULY");
            }
            catch (Exception ex)
            {
                return Ardalis.Result.Result.Error(ex.Message);
            }
        }
    }
}
