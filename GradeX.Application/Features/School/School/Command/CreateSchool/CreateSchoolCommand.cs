using GradeX.Application.Common.Response;
using GradeX.Application.Features.School.School.Queries.GetById;
using GradeX.Application.Helpers.UploadHelper;
using GradeX.Domain.Entities.Education;
using GradeX.Domain.Entities.LookUps;
using GradeX.Domain.Entities.School;
using Microsoft.AspNetCore.Hosting;
using System;
using System.Reflection.PortableExecutable;

namespace GradeX.Application.Features.School.School.Command.CreateSchool
{
    public class CreateSchoolCommand : IRequest<Ardalis.Result.Result<GetAllSchoolDto>>
    {
        public SchoolDto createSchoolDto { get; set; } = new();
    }

    public class CreateSchoolCommandHandler(IUnitOfWork _unitOfWork, IWebHostEnvironment _hosting, IMediator _mediator) :
        IRequestHandler<CreateSchoolCommand, Ardalis.Result.Result<GetAllSchoolDto>>
    {

        public async Task<Ardalis.Result.Result<GetAllSchoolDto>> Handle(CreateSchoolCommand request, CancellationToken cancellationToken)
        {
            try
            {
                if (request == null)
                    return Ardalis.Result.Result.Error("NODATA_PROVIDED");

                var oldAcademicSystem = await _unitOfWork.Repository<AcademicSystem>()
                    .GetAllAsNoTracking(x => x.Id == request.createSchoolDto.AcademicSystemId && !x.IsDeleted)
                    .FirstOrDefaultAsync(cancellationToken);

     

                // 2) Create NEW academic system with SAME names
                var newAcademicSystem = new AcademicSystem
                {
                    NameAr = oldAcademicSystem.NameAr,
                    NameEn = oldAcademicSystem.NameEn,

                };

                // 3) Add subsystems (join rows) to the NEW academic system
                newAcademicSystem.AcademicsystemSubSystem =
                    (request.createSchoolDto.subSystemIds ?? new List<Guid>())
                        .Distinct()
                        .Select(id => new AcademicsystemSubSystem
                        {
                            AcademicSubSystemId = id
                        })
                        .ToList();
                var school = new Domain.Entities.School.School
                {
                    NameAr = request.createSchoolDto.NameAr,
                    NameEn = request.createSchoolDto.NameEn,
                   
                    FoundingDate = request.createSchoolDto.FoundingDate,
                    Description = request.createSchoolDto.Description,
                    Services = request.createSchoolDto.Services,
                    NumberOfStudents = request.createSchoolDto.NumberOfStudents,
                    NumberOfTeachers = request.createSchoolDto.NumberOfTeachers,
                    IsCurrentSystem = request.createSchoolDto.IsCurrentSystem,
                    Email = request.createSchoolDto.Email,
                    WebSite = request.createSchoolDto.WebSite,
                    PhoneNumber = request.createSchoolDto.PhoneNumber,
                    LandlineNumber = request.createSchoolDto.LandlineNumber,
                    CommunicationOfficer = request.createSchoolDto.CommunicationOfficer,
                    OtherBranches = request.createSchoolDto.OtherBranches,
                    SchoolStatus = request.createSchoolDto.SchoolStatus,
                    SchoolGender = request.createSchoolDto.SchoolGender,
                    AcademicSystem= newAcademicSystem

                };

                //المراحل التعليمية 
                if (request.createSchoolDto.SchoolStageIds != null && request.createSchoolDto.SchoolStageIds.Any())
                {
                    foreach (var stageId in request.createSchoolDto.SchoolStageIds)
                    {
                        var existingStage = await _unitOfWork.LKRepository<LKSchoolStage>().GetByIdAsync(stageId);
                        if (existingStage != null && existingStage.IsSeed)
                        {
                            school.SchoolStages.Add(new SchoolStage
                            {
                                LKSchoolStageId = stageId
                            });
                        }
                    }
                }

                //مميزات التطبيق
                if (request.createSchoolDto.ApplicationFeaturesId?.Any() == true)
                {
                    foreach (var featureId in request.createSchoolDto.ApplicationFeaturesId)
                    {
                        school.SchoolApplicationFeatures.Add(new SchoolApplicationFeature
                        {
                            LKApplicationFeatureId = featureId
                        });
                    }
                }
                //البيانات المالية
                if (request.createSchoolDto.FinancialData != null)
                {
                    school.FinancialData = new FinancialData
                    {
                        BankName = request.createSchoolDto.FinancialData.BankName,
                        IBAN = request.createSchoolDto.FinancialData.IBAN,
                        AccountNumber = request.createSchoolDto.FinancialData.AccountNumber
                    };
                }

                //تراخيص او شهادات المدرسة
                if (request.createSchoolDto.LicensesAttachments?.Any() == true)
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

                //مرافق المدرسة
                if (request.createSchoolDto.Facilities?.Any() == true)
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
                                // لو الـ Id مش موجود فعلًا في قاعدة البيانات نضيف جديد
                                facilityToAdd = new Domain.Entities.LookUps.LKFacilities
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
                        //رفع تصاريح او شهادات المباني
                        if (facilityDto.LicensesAttachmentFacilitiesDto?.Any() == true)
                        {
                            foreach (var attach in facilityDto.LicensesAttachmentFacilitiesDto)
                            {
                                var path = await Upload.UploadFileSmartAsync(
                                    attach.AttachmentFile,
                                    _hosting,
                                    $"Facilities/{facilityDto.ArabicName}/Attachments"
                                );

                                if (path == "نوع الملف غير مسموح." || path == "حجم الملف كبير." || path == "الملف فارغ.")
                                    return Ardalis.Result.Result.Error(path);

                                facilityToAdd.LicensesAttachmentsFacilities.Add(new LicensesAttachmentsFacilities
                                {
                                    AttachmentName = attach.AttachmentName,
                                    FileName = attach.AttachmentFile.FileName,
                                    FileUrl = path
                                });
                            }
                        }

                        // ربط المرفق الجديد بالمدرسة (صف جديد)
                        school.Facilities.Add(facilityToAdd);
                    }
                }
                var random = new Random();
                //فروع المدرسة
                if (request.createSchoolDto.SchoolBranches != null && request.createSchoolDto.SchoolBranches.Any())
                {
                    foreach (var branch in request.createSchoolDto.SchoolBranches)
                    {
                        var country = await _unitOfWork.LKRepository<LKCountries>().GetByIdAsync(branch.LKCountryId);
                        var countryCode = country?.CountryCode ?? "XX"; 

                        // توليد الكود من أول حرفين من المدينة + سنة تأسيس المدرسة + رقمين عشوائيين
                        var cityCode = branch.City.Length >= 2 ? branch.City.Substring(0, 2).ToUpper() : branch.City.ToUpper();
                        var year = request.createSchoolDto.FoundingDate.Year.ToString();
                        var randomNumber = random.Next(10, 99);

                        var codeSchoolCity = $"{countryCode}{cityCode}{year}{randomNumber}";

                        school.SchoolBranches.Add(new SchoolBranches
                        {
                            LKCountryId = branch.LKCountryId,
                            City = branch.City,
                            CodeSchoolCity = codeSchoolCity,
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
                await _unitOfWork.Repository<AcademicSystem>().AddAsync(newAcademicSystem);
                await _unitOfWork.Repository<Domain.Entities.School.School>().AddAsync(school);
                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitAsync();

                var result = await _mediator.Send(new GetSchoolByIdQuery { Id = school.Id });

                return Ardalis.Result.Result.Success(result, "ADDED_SUCCESSFULY");
            }
            catch (Exception ex)
            {
                return Ardalis.Result.Result.Error(ex.Message);
            }
        }
    }
}
