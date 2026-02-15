namespace GradeX.Application.Features.School.School.Command.CreateSchool
{
    public class CreateSchoolCommand : IRequest<Ardalis.Result.Result<GetAllSchoolDto>>
    {
        public SchoolDto createSchoolDto { get; set; } = new();
    }

    public class CreateSchoolCommandHandler(
        IUnitOfWork _unitOfWork, IWebHostEnvironment _hosting, IMediator _mediator) :
        IRequestHandler<CreateSchoolCommand, Ardalis.Result.Result<GetAllSchoolDto>>
    {
        public async Task<Ardalis.Result.Result<GetAllSchoolDto>> Handle(CreateSchoolCommand request, CancellationToken cancellationToken)
        {
            try
            {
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
                    AcademicSystemSchools = request.createSchoolDto.AcademicSystemIds.Select(a => new AcademicSystemSchool
                    {
                        AcademicSystemId = a
                    }).ToList(),
                    AcademicSubSystemSchools = request.createSchoolDto.subSystemIds.Select(a => new AcademicSubSystemSchool
                    {
                        AcademicSubSystemId = a
                    }).ToList(),
                };

                //المراحل التعليمية 
                //if (request.createSchoolDto.SchoolStageIds != null && request.createSchoolDto.SchoolStageIds.Any())
                //{
                //    foreach (var stageId in request.createSchoolDto.SchoolStageIds)
                //    {
                //        var existingStage = await _unitOfWork.LKRepository<LKSchoolStage>().GetByIdAsync(stageId);
                //        if (existingStage != null && existingStage.IsSeed)
                //        {
                //            school.SchoolStages.Add(new SchoolStage
                //            {
                //                LKSchoolStageId = stageId
                //            });
                //        }
                //    }
                //}
                school.SchoolStages = request.createSchoolDto.SchoolStageIds?
                    .Select(id => new SchoolStage { LKSchoolStageId = id })
                    .ToList() ?? new List<SchoolStage>();
                //مميزات التطبيق
                school.SchoolApplicationFeatures = request.createSchoolDto.ApplicationFeaturesId?
                .Select(id => new SchoolApplicationFeature { LKApplicationFeatureId = id })
                .ToList() ?? new List<SchoolApplicationFeature>();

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

                //تراخيص أو شهادات المدرسة 
                if (request.createSchoolDto.LicensesAttachments?.Any() == true)
                {
                    var licenseTasks = request.createSchoolDto.LicensesAttachments.Select(async attachment =>
                    {
                        var path = await Upload.UploadFileSmartAsync(
                            attachment.AttachmentFile,
                            _hosting,
                            "Schools/" + Guid.NewGuid() + "LicensesAttachments");

                        return new LicensesAttachment
                        {
                            AttachmentName = attachment.AttachmentName ?? "",
                            FileName = attachment.AttachmentFile.FileName,
                            FileUrl = path
                        };
                    }).ToList();

                    var licenseResults = await Task.WhenAll(licenseTasks);

                    foreach (var item in licenseResults)
                        school.LicensesAttachments.Add(item);
                }

                //مرافق المدرسة  
                if (request.createSchoolDto.Facilities?.Any() == true)
                {
                    foreach (var facilityDto in request.createSchoolDto.Facilities)
                    {
                        var imagePath = facilityDto.ImageUrl != null
                            ? await Upload.UploadImage(facilityDto.ImageUrl, _hosting, $"Facilities/{facilityDto.ImageUrl.FileName}/Images")
                            : null;

                        LKFacilities facilityToAdd = null;

                        if (facilityDto.Id != null)
                        {
                            var existingFacility = await _unitOfWork.LKRepository<LKFacilities>()
                                .GetByIdAsync(facilityDto.Id.Value);

                            facilityToAdd = existingFacility != null
                                ? new LKFacilities
                                {
                                    ArabicName = facilityDto.ArabicName ?? existingFacility.ArabicName,
                                    EnglishName = facilityDto.EnglishName ?? existingFacility.EnglishName,
                                    Description = facilityDto.Description ?? existingFacility.Description,
                                    ImageUrl = imagePath ?? existingFacility.ImageUrl
                                }
                                : new LKFacilities
                                {
                                    ArabicName = facilityDto.ArabicName,
                                    EnglishName = facilityDto.EnglishName,
                                    Description = facilityDto.Description,
                                    ImageUrl = imagePath
                                };
                        }
                        else
                        {
                            facilityToAdd = new LKFacilities
                            {
                                ArabicName = facilityDto.ArabicName,
                                EnglishName = facilityDto.EnglishName,
                                Description = facilityDto.Description,
                                ImageUrl = imagePath
                            };
                        }

                        // رفع تراخيص المبنى parallel (I/O فقط)
                        if (facilityDto.LicensesAttachmentFacilitiesDto?.Any() == true)
                        {
                            var attachTasks = facilityDto.LicensesAttachmentFacilitiesDto.Select(async attach =>
                            {
                                var path = await Upload.UploadFileSmartAsync(
                                    attach.AttachmentFile,
                                    _hosting,
                                    $"Facilities/{facilityDto.ArabicName}/Attachments"
                                );

                                return new LicensesAttachmentsFacilities
                                {
                                    AttachmentName = attach.AttachmentName ?? "",
                                    FileName = attach.AttachmentFile.FileName,
                                    FileUrl = path
                                };
                            });

                            var attachResults = await Task.WhenAll(attachTasks);

                            foreach (var attach in attachResults)
                                facilityToAdd.LicensesAttachmentsFacilities.Add(attach);
                        }

                        // إضافة المرفق النهائي للمدرسة
                        school.Facilities.Add(facilityToAdd);
                    }
                }

                // فروع المدرسة
                if (request.createSchoolDto.SchoolBranches != null && request.createSchoolDto.SchoolBranches.Any())
                {
                    var random = new Random();

                    foreach (var branchDto in request.createSchoolDto.SchoolBranches)
                    {
                        var country = await _unitOfWork.LKRepository<LKCountries>().GetByIdAsync(branchDto.LKCountryId);
                        var countryCode = country?.CountryCode ?? "XX";

                        var cityCode = branchDto.City.Length >= 2 ? branchDto.City.Substring(0, 2).ToUpper() : branchDto.City.ToUpper();
                        var year = request.createSchoolDto.FoundingDate.Year.ToString();
                        var randomNumber = random.Next(10, 99);

                        var codeSchoolCity = $"{countryCode}{cityCode}{year}{randomNumber}";

                        var branch = new SchoolBranches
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
                            Longitude = branchDto.Longitude
                        };

                        //صور المدرسة
                        if (branchDto.SchoolImageAttachmentsDto?.Any() == true)
                        {
                            var uploadTasks = branchDto.SchoolImageAttachmentsDto.Select(async file =>
                            {
                                var path = await Upload.UploadFileSmartAsync(
                                    file.AttachmentFile,
                                    _hosting,
                                    $"SchoolBranches/{branchDto.City}/Images/{Guid.NewGuid()}"
                                );

                                return new Domain.Entities.School.SchoolAttacment
                                {
                                    FileName = file.AttachmentFile.FileName,
                                    FileUrl = path
                                };
                            }).ToList();

                            var uploadedAttachments = await Task.WhenAll(uploadTasks);

                            foreach (var attach in uploadedAttachments)
                                branch.SchoolAttacments.Add(attach);
                        }

                        school.SchoolBranches.Add(branch);
                    }
                }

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
