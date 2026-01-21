using GradeX.Application.Features.School.School.Queries.GetById;
using GradeX.Application.Helpers.UploadHelper;
using GradeX.Domain.Entities.LookUps;
using GradeX.Domain.Entities.School;
using Microsoft.AspNetCore.Hosting;
using System.Net.Mail;

namespace GradeX.Application.Features.School.School.Command.UpdateSchool
{
    public class UpdateSchoolCommand : IRequest<Ardalis.Result.Result<GetAllSchoolDto>>
    {
        public Guid Id { get; set; }
        public SchoolDto SchoolDto { get; set; } = new();
    }

    public class UpdateSchoolCommandHandler(IUnitOfWork _unitOfWork, IWebHostEnvironment _hosting, IMediator _mediator)
        : IRequestHandler<UpdateSchoolCommand, Ardalis.Result.Result<GetAllSchoolDto>>
    {
        public async Task<Ardalis.Result.Result<GetAllSchoolDto>> Handle(UpdateSchoolCommand request, CancellationToken cancellationToken)
        {
            if (request == null)
                return Ardalis.Result.Result.Error("NODATA_PROVIDED");

            var schoolRepo = _unitOfWork.Repository<Domain.Entities.School.School>();
            var school = await schoolRepo.GetByIdAsync(request.Id);

            if (school == null)
                return Ardalis.Result.Result.Error("NOT_FOUND");

            school.NameAr = request.SchoolDto.NameAr;
            school.NameEn = request.SchoolDto.NameEn;
            school.FoundingDate = request.SchoolDto.FoundingDate;
            school.Description = request.SchoolDto.Description;
            school.Services = request.SchoolDto.Services;
            school.NumberOfStudents = request.SchoolDto.NumberOfStudents;
            school.NumberOfTeachers = request.SchoolDto.NumberOfTeachers;
            school.IsCurrentSystem = request.SchoolDto.IsCurrentSystem;
            school.Email = request.SchoolDto.Email;
            school.WebSite = request.SchoolDto.WebSite;
            school.PhoneNumber = request.SchoolDto.PhoneNumber;
            school.LandlineNumber = request.SchoolDto.LandlineNumber;
            school.CommunicationOfficer = request.SchoolDto.CommunicationOfficer;
            school.OtherBranches = request.SchoolDto.OtherBranches;
            school.SchoolStatus = request.SchoolDto.SchoolStatus;
            school.SchoolGender = request.SchoolDto.SchoolGender;

            // School Stages
            if (request.SchoolDto.SchoolStageIds != null)
            {
                var existingStages = school.SchoolStages.ToList();

                var newStageIds = request.SchoolDto.SchoolStageIds;

                var stagesToRemove = existingStages
                    .Where(es => !newStageIds.Contains(es.LKSchoolStageId))
                    .ToList();

                foreach (var stage in stagesToRemove)
                {
                    await _unitOfWork.Repository<SchoolStage>().DeleteAsync(stage);
                }
                var existingStageIds = existingStages.Select(es => es.LKSchoolStageId).ToList();

                var stagesToAdd = newStageIds
                    .Where(id => !existingStageIds.Contains(id))
                    .ToList();

                foreach (var stageId in stagesToAdd)
                {
                    var existingStage = await _unitOfWork.LKRepository<LKSchoolStage>().GetByIdAsync(stageId);
                    if (existingStage != null && existingStage.IsSeed)
                    {
                        school.SchoolStages.Add(new SchoolStage
                        {
                            LKSchoolStageId = stageId,
                            SchoolId = school.Id
                        });
                    }
                }
            }

            await _unitOfWork.Repository<AcademicSubSystemSchool>().DeleteRangeAsync(school.AcademicSubSystemSchools);
            if (request.SchoolDto.subSystemIds.Any()) 
            { 
                school.AcademicSubSystemSchools=request.SchoolDto.subSystemIds.Select(a=> new AcademicSubSystemSchool
                {
                    AcademicSubSystemId=a,
                    SchoolId=school.Id
                }).ToList();
            }
            await _unitOfWork.Repository<AcademicSystemSchool>().DeleteRangeAsync(school.AcademicSystemSchools);
            if (request.SchoolDto.AcademicSystemIds.Any())
            {
                school.AcademicSystemSchools = request.SchoolDto.AcademicSystemIds.Select(a => new AcademicSystemSchool
                {
                    AcademicSystemId = a,
                    SchoolId = school.Id
                }).ToList();
            }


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
            // School Branches
            if (request.SchoolDto.SchoolBranches != null && request.SchoolDto.SchoolBranches.Any())
            {
                var existingBranches = school.SchoolBranches.ToList();

                // امسح الفروع اللي مش موجودة في DTO
                var branchesToRemove = existingBranches
                    .Where(b => !request.SchoolDto.SchoolBranches.Any(dto => dto.City == b.City && dto.LKCountryId == b.LKCountryId))
                    .ToList();

                foreach (var branch in branchesToRemove)
                {
                    await _unitOfWork.Repository<SchoolBranches>().DeleteAsync(branch);
                }

                foreach (var branchDto in request.SchoolDto.SchoolBranches)
                {
                    // لو الفرع موجود بالفعل نخليه كما هو
                    var existingBranch = existingBranches
                    .FirstOrDefault(b =>
                        b.City == branchDto.City &&
                        b.LKCountryId == branchDto.LKCountryId &&
                        b.Neighborhood == branchDto.Neighborhood &&
                        b.Street == branchDto.Street        // لو عايزة تحديد أدق
                    );


                    if (existingBranch != null)
                    {
                        // حدث باقي البيانات بدون تغيير CodeSchoolCity
                        existingBranch.Neighborhood = branchDto.Neighborhood;
                        existingBranch.Region = branchDto.Region;
                        existingBranch.Street = branchDto.Street;
                        existingBranch.buildingNumber = branchDto.buildingNumber;
                        existingBranch.ZipCode = branchDto.ZipCode;
                        existingBranch.BuildingCount = branchDto.BuildingCount;
                        existingBranch.ClassCount = branchDto.ClassCount;
                        existingBranch.SchoolSpace = branchDto.SchoolSpace;
                        existingBranch.Latitude = branchDto.Latitude;
                        existingBranch.Longitude = branchDto.Longitude;
                    }
                    else
                    {
                        // الفرع جديد → نولّد CodeSchoolCity كما في الإضافة
                        var country = await _unitOfWork.LKRepository<LKCountries>().GetByIdAsync(branchDto.LKCountryId);
                        var countryCode = country?.CountryCode ?? "XX";
                        var cityCode = branchDto.City.Length >= 2 ? branchDto.City.Substring(0, 2).ToUpper() : branchDto.City.ToUpper();
                        var year = school.FoundingDate.Year.ToString();
                        var random = new Random();
                        var randomNumber = random.Next(10, 99);
                        var codeSchoolCity = $"{countryCode}{cityCode}{year}{randomNumber}";

                        school.SchoolBranches.Add(new SchoolBranches
                        {
                            LKCountryId = branchDto.LKCountryId,
                            City = branchDto.City,
                            CodeSchoolCity = codeSchoolCity,
                            Neighborhood = branchDto.Neighborhood,
                            Region = branchDto.Region,
                            Street = branchDto.Street,
                            buildingNumber = branchDto.buildingNumber,
                            ZipCode = branchDto.ZipCode,
                            BuildingCount = branchDto.BuildingCount,
                            ClassCount = branchDto.ClassCount,
                            SchoolSpace = branchDto.SchoolSpace,
                            Latitude = branchDto.Latitude,
                            Longitude = branchDto.Longitude,
                            SchoolId = school.Id
                        });
                    }
                }
            }

            // Facilities
            if (request.SchoolDto.Facilities != null && request.SchoolDto.Facilities.Any())
            {
                var allOldFilePaths = request.SchoolDto.Facilities
                   .Where(f => f.OldFacilitiesFilePath != null)
                   .SelectMany(f => f.OldFacilitiesFilePath)
                   .ToList();

                var oldAttachments = school.Facilities
                    .SelectMany(f => f.LicensesAttachmentsFacilities)
                    .ToList();


                if (allOldFilePaths == null || !allOldFilePaths.Any())
                {
                    foreach (var attachment in oldAttachments)
                    {
                        await _unitOfWork.Repository<LicensesAttachmentsFacilities>().DeleteAsync(attachment);
                    }
                }
                else
                {
                    var attachmentsToDelete = oldAttachments
                        .Where(a => !allOldFilePaths.Contains(a.FileUrl))
                        .ToList();

                    foreach (var attachment in attachmentsToDelete)
                    {
                        await _unitOfWork.Repository<LicensesAttachmentsFacilities>().DeleteAsync(attachment);
                    }
                }

                foreach (var facilityDto in request.SchoolDto.Facilities)
                {
                    // رفع الصورة الأساسية لو موجودة
                    var imagePath = facilityDto.ImageUrl != null
                        ? await Upload.UploadImage(facilityDto.ImageUrl, _hosting, $"Facilities/{facilityDto.ImageUrl.FileName}/Images")
                        : null;

                    // تهيئة المرفق الجديد
                    LKFacilities facilityToAdd = new LKFacilities
                    {
                        ArabicName = facilityDto.ArabicName,
                        EnglishName = facilityDto.EnglishName,
                        Description = facilityDto.Description,
                        ImageUrl = imagePath,
                        LicensesAttachmentsFacilities = new List<LicensesAttachmentsFacilities>()
                    };

                    // لو Id موجود يبقى نجيب البيانات القديمة
                    if (facilityDto.Id != null)
                    {
                        var existingFacility = await _unitOfWork.LKRepository<LKFacilities>()
                            .GetByIdAsync(facilityDto.Id.Value);

                        if (existingFacility != null)
                        {
                            facilityToAdd.ArabicName = facilityDto.ArabicName ?? existingFacility.ArabicName;
                            facilityToAdd.EnglishName = facilityDto.EnglishName ?? existingFacility.EnglishName;
                            facilityToAdd.Description = facilityDto.Description ?? existingFacility.Description;
                            facilityToAdd.ImageUrl = imagePath ?? existingFacility.ImageUrl;
                        }
                    }

                    // رفع ملفات التراخيص الجديدة (Attachments)
                    if (facilityDto.LicensesAttachmentFacilitiesDto != null && facilityDto.LicensesAttachmentFacilitiesDto.Any())
                    {
                        foreach (var attachment in facilityDto.LicensesAttachmentFacilitiesDto)
                        {
                            var path = await Upload.UploadFileSmartAsync(
                                attachment.AttachmentFile,
                                _hosting,
                                "Schools/" + Guid.NewGuid() + "/LicensesAttachments");

                            if (path == "نوع الملف غير مسموح." || path == "حجم الملف كبير." || path == "الملف فارغ.")
                                return Ardalis.Result.Result.Error(path);

                            var newAttachment = new LicensesAttachmentsFacilities
                            {
                                AttachmentName = attachment.AttachmentName,
                                FileName = attachment.AttachmentFile.FileName,
                                FileUrl = path
                            };

                            facilityToAdd.LicensesAttachmentsFacilities.Add(newAttachment);
                        }
                    }

                    // أضف المرفق الجديد للمدرسة
                    school.Facilities.Add(facilityToAdd);
                }
            }


            // Licenses Attachments
            if (request.SchoolDto.OldFilePath == null || !request.SchoolDto.OldFilePath.Any())
            {
                // امسح كل التراخيص القديمة
                var oldAttachments = school.LicensesAttachments.ToList();
                foreach (var attachment in oldAttachments)
                {
                    await _unitOfWork.Repository<LicensesAttachment>().DeleteAsync(attachment);
                }
            }
            else
            {
                // امسح فقط اللي مش موجود في OldFilePath
                var attachmentsToDelete = school.LicensesAttachments
                    .Where(a => !request.SchoolDto.OldFilePath.Contains(a.FileUrl))
                    .ToList();

                foreach (var attachment in attachmentsToDelete)
                {
                    await _unitOfWork.Repository<LicensesAttachment>().DeleteAsync(attachment);
                }
            }
            if (request.SchoolDto.LicensesAttachments != null && request.SchoolDto.LicensesAttachments.Any())
            {
                foreach (var attachment in request.SchoolDto.LicensesAttachments)
                {
                    var path = await Upload.UploadFileSmartAsync(
                        attachment.AttachmentFile,
                        _hosting,
                        "Schools/" + Guid.NewGuid() + "/LicensesAttachments"
                    );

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

            var result = await _mediator.Send(new GetSchoolByIdQuery { Id = school.Id });

            return Ardalis.Result.Result.Success(result, "UPDATED_SUCCESSFUL");
        }
    }
}
