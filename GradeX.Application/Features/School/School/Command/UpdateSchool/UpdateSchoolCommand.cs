using GradeX.Application.Helpers.UploadHelper;
using GradeX.Domain.Entities.LookUps;
using GradeX.Domain.Entities.School;
using Microsoft.AspNetCore.Hosting;

namespace GradeX.Application.Features.School.School.Command.UpdateSchool
{
    public class UpdateSchoolCommand : IRequest<Ardalis.Result.Result<SchoolDto>>
    {
        public Guid Id { get; set; }
        public SchoolDto SchoolDto { get; set; } = new();
    }

    public class UpdateSchoolCommandHandler(IUnitOfWork _unitOfWork, IWebHostEnvironment _hosting)
        : IRequestHandler<UpdateSchoolCommand, Ardalis.Result.Result<SchoolDto>>
    {
        public async Task<Ardalis.Result.Result<SchoolDto>> Handle(UpdateSchoolCommand request, CancellationToken cancellationToken)
        {
            if (request == null)
                return Ardalis.Result.Result.Error("NODATA_PROVIDED");

            var schoolRepo = _unitOfWork.Repository<Domain.Entities.School.School>();
            var school = await schoolRepo.GetByIdAsync(request.Id);

            if (school == null)
                return Ardalis.Result.Result.Error("NOT_FOUND");

            school.Name = request.SchoolDto.Name;
            school.AcademicSystemId = request.SchoolDto.AcademicSystemId;
            school.FoundingDate = request.SchoolDto.FoundingDate;
            school.Description = request.SchoolDto.Description;
            school.Services = request.SchoolDto.Services;
            school.NumberOfStudents = request.SchoolDto.NumberOfStudents;
            school.NumberOfTeachers = request.SchoolDto.NumberOfTeachers;
            school.IsCurrentSystem = request.SchoolDto.IsCurrentSystem;
            school.LKApplicationFeaturesId = request.SchoolDto.ApplicationFeaturesId;
            school.Email = request.SchoolDto.Email;
            school.WebSite = request.SchoolDto.WebSite;
            school.PhoneNumber = request.SchoolDto.PhoneNumber;
            school.LandlineNumber = request.SchoolDto.LandlineNumber;
            school.CommunicationOfficer = request.SchoolDto.CommunicationOfficer;
            school.Neighborhood = request.SchoolDto.Neighborhood;
            school.Region = request.SchoolDto.Region;
            school.OtherBranches = request.SchoolDto.OtherBranches;
            school.SchoolStatus = request.SchoolDto.SchoolStatus;

            // Financial Data
            if (request.SchoolDto.FinancialData != null)
            {
                if (school.FinancialData == null)
                {
                    school.FinancialData = new FinancialData
                    {
                        BankName = request.SchoolDto.FinancialData.BankName,
                        IBAN = request.SchoolDto.FinancialData.IBAN,
                        AccountNumber = request.SchoolDto.FinancialData.AccountNumber,
                        SchoolId = school.Id
                    };
                }
                else
                {
                    school.FinancialData.BankName = request.SchoolDto.FinancialData.BankName;
                    school.FinancialData.IBAN = request.SchoolDto.FinancialData.IBAN;
                    school.FinancialData.AccountNumber = request.SchoolDto.FinancialData.AccountNumber;
                }
            }

            // School Branches
            if (request.SchoolDto.SchoolBranches != null && request.SchoolDto.SchoolBranches.Any())
            {
                school.SchoolBranches.Clear();
                foreach (var branch in request.SchoolDto.SchoolBranches)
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
                        Longitude = branch.Longitude,
                        SchoolId = school.Id
                    });
                }
            }

            // Facilities
            if (request.SchoolDto.Facilities != null && request.SchoolDto.Facilities.Any())
            {
                var oldFacilities = school.Facilities.ToList();
                foreach (var f in oldFacilities)
                {
                   await _unitOfWork.LKRepository<LKFacilities>().DeleteAsync(f);
                }

                foreach (var facilityDto in request.SchoolDto.Facilities)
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

            // Licenses Attachments
            if (request.SchoolDto.LicensesAttachments != null && request.SchoolDto.LicensesAttachments.Any())
            {
                school.LicensesAttachments.Clear();
                foreach (var attachment in request.SchoolDto.LicensesAttachments)
                {
                    var path = await Upload.UploadFileSmartAsync(
                        attachment.AttachmentFile, _hosting, "Schools/" + Guid.NewGuid() + "LicensesAttachments");

                    if (path == "نوع الملف غير مسموح." || path == "حجم الملف كبير." || path == "الملف فارغ.")
                        return Ardalis.Result.Result.Error(path);

                    school.LicensesAttachments.Add(new LicensesAttachment
                    {
                        AttachmentName = attachment.AttachmentName,
                        FileName = attachment.AttachmentFile.FileName,
                        FileUrl = path
                    });
                }
            }

            await schoolRepo.UpdateAsync(school);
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
                Facilities = school.Facilities?.Select(f => new FacilitiesDto
                {
                    ArabicName = f.ArabicName,
                    EnglishName = f.EnglishName,
                    Description = f.Description,
                    ImageUrl = null,
                    SchoolId = f.SchoolId ?? Guid.Empty
                }).ToList() ?? new List<FacilitiesDto>(),
                LicensesAttachments = school.LicensesAttachments?.Select(a => new LicensesAttachmentDto
                {
                    FileName = a.AttachmentName ?? a.FileName,
                    FilePath = a.FileUrl,
                    SchoolId = a.SchoolId
                }).ToList() ?? new List<LicensesAttachmentDto>(),
                SchoolBranches = school.SchoolBranches?.Select(b => new SchoolBranchesDto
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
                    Latitude = b.Latitude,
                    Longitude = b.Longitude,
                    SchoolId = b.SchoolId
                }).ToList() ?? new List<SchoolBranchesDto>()
            };

            return Ardalis.Result.Result.Success(resultDtos, "UPDATED_SUCCESSFULY");
        }
    }
}
