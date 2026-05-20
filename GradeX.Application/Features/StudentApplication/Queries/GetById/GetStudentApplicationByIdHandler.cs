namespace GradeX.Application.Features.StudentApplications.Queries.GetById
{
    public class GetStudentApplicationByIdHandler(
        IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer, ICurrentLanguage _currentLanguage)
        : IRequestHandler<GetStudentApplicationByIdQuery, ResponseResult<StudentApplicationDto>>
    {
        public async Task<ResponseResult<StudentApplicationDto>> Handle(GetStudentApplicationByIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var lang = _currentLanguage.Language;

                var entity = await _unitOfWork.Repository<Domain.Entities.Students.StudentApplication>()
                            .GetAllAsTracking(x => x.Id == request.Id)
                          .Select(x => new StudentApplicationDto
                          {
                              Id = x.Id,
                              StudentId = x.StudentId,
                              IdentityType = x.IdentityType.Value,
                              DateOfBirth = x.Student.DateOfBirth,
                              InstallmentPlanId = x.InstallmentPlanId,
                              Classroomid = x.Student.ClassroomId,
                              LKSchoolStageId = x.Student.Grade.LKSchoolStageId,
                              
                              LKSchoolStageName = x.Grade.LKSchoolStage != null 
                              ? (lang.Localize(x.Grade.LKSchoolStage.ArabicName ?? "", x.Grade.LKSchoolStage.EnglishName ?? "")) 
                              : null,
                              CreatedDate = x.Created,
                              NationalityId = x.Student.NationalityId,
                              NationalityName = x.Student.Nationality != null
                              ? (lang.Localize(x.Student.Nationality.ArabicName?? "", x.Student.Nationality.EnglishName ?? ""))
                              : null,
                              SchoolBrancheId = x.SchoolBrancheId,
                              SchoolName = lang.Localize(x.SchoolBranche.School.NameAr ?? "", x.SchoolBranche.School.NameEn ?? ""),
                              SecondName = x.Student.SecondName,
                              FirstName = x.Student.FirstName,
                              ThirdName = x.Student.ThirdName,
                              FourthName = x.Student.FourthName,
                              GradeId = x.GradeId,
                              GradeName = lang.Localize(x.Grade.NameAr ?? "", x.Grade.NameEn ?? ""),
                              GuardianName = x.GuardianName,
                              Status = x.Status,
                              StudentPhotoPath = x.StudentPhotoPath,
                              HasPreviousSchool = x.HasPreviousSchool,
                              PreviousSchoolName = x.PreviousSchoolName,
                              GuardianIdentityPath = x.GuardianIdentityPath,
                              lKPaymentMethodId = x.lKPaymentMethodId,
                              EducationalCustodyPath = x.EducationalCustodyPath,
                              Total = x.Total,
                              
                              EditRequest= x.EditRequest,
                              TuitionFeesId = x.TuitionFeesId,
                              TuitionAmount = x.TuitionFees.TuitionAmount,
                              PaymentMethod = lang.Localize(x.lKPaymentMethod.ArabicName ?? "", x.lKPaymentMethod.EnglishName ?? ""),
                              VaccinationCertificatePath = x.VaccinationCertificatePath,
                              FamilyCardPath = x.FamilyCardPath,
                              RelationshipType = x.RelationshipType,
                              LastEducationCertificatePath = x.LastEducationCertificatePath,
                              Services = x.TuitionFees.Services.Select(x => lang.Localize(x.NameAr ?? "", x.NameEn ?? "")).ToList(),
                              Offers = x.StudentApplicationOffers.Select(o => new StudentOffer
                              {
                                  Id = o.OfferId,
                                  OfferType = o.Offer.OfferType,
                                  Amount = o.Offer.Amount,
                                  Name = lang.Localize(o.Offer.NameAr ?? "", o.Offer.NameEn ?? ""),
                                  Percentage = o.Offer.Percentage,


                              }).ToList(),
                              PaidServices = x.StudentAspplicationPaidService.Select(s => new StudentPaidService
                              {
                                  Id = s.TuitionFeesPaidServiceId,
                                  Name = lang.Localize(s.TuitionFeesPaidService.NameAr ?? "", s.TuitionFeesPaidService.NameEn ?? ""),
                                  Amount = s.TuitionFeesPaidService.Amount,

                              }).ToList(),
                              Books = x.StudentApplicationBooks.Select(x => new StudentBooks()
                              {
                                  Id = x.BookId,
                                  Name = x.Book.Name,
                                  Price = x.Book.Price,
                                  FilePath = x.Book.FilePath,
                                  FileName = x.Book.FileName,
                                  Code = x.Book.Code,

                              }).ToList(),
                              ParentInfo = x.Student.Parent != null ? new StudentParentDto()
                              {
                                  ParentId = x.Student.ParentId,
                                  Email = x.Student.Parent.User.Email,
                                  PhoneNumber = x.Student.Parent.User.PhoneNumber,
                                  LKCountryId = x.Student.Parent.User.LKCountryId,
                                  LKCountryName = lang.Localize(x.Student.Parent.User.lKCountries.ArabicName ?? "", x.Student.Parent.User.lKCountries.EnglishName ?? ""),
                                  DistrictName = x.Student.Parent.User.DistrictName,
                                  StreetName = x.Student.Parent.User.StreetName,
                                  BuildingNumber =x.Student.Parent.User.BuildingNumber,
                                  CityId = x.Student.Parent.User.CityId,
                                  CityName = lang.Localize(x.Student.Parent.User.City.ArabicName ?? "", x.Student.Parent.User.City.EnglishName ?? ""),
                              } : null,
                              FatherEducationalCertificatePath =   x.FatherEducationalCertificatePath,
                              FatherName = x.FatherName,
                              FatherIdentityPath = x.FatherIdentityPath,
                              MotherEducationalCertificatePath =x.MotherEducationalCertificatePath,
                              MotherName = x.MotherName,
                              MotherIdentityPath = x.MotherIdentityPath,

                          })
                            .FirstOrDefaultAsync(cancellationToken);



                var today = DateTime.Today;

                var interview = await _unitOfWork.Repository<Domain.Entities.Students.StudentInterview>()
                    .GetAllAsTracking(x =>
                        x.StudentId == entity.StudentId &&
                        x.SchoolBranchesId == entity.SchoolBrancheId)
                    .OrderBy(i => i.InterviewDate)          // 👈 الأقرب تاريخ
                    .Select(i => new
                    {
                        i.InterviewDate,
                        i.StartTime,
                        i.EndTime
                    })
                    .FirstOrDefaultAsync(cancellationToken);


                if (entity == null)
                    return ResponseResult<StudentApplicationDto>.Error(_localizer["NOT_FOUND"]);

                if(interview != null)
                {
                    entity.InterviewDto = new StudentApplicationInterviewDto
                    {
                        InterviewDate=interview.InterviewDate,
                        StartTime=interview.StartTime,
                        EndTime=interview.EndTime

                    };

                }
                return ResponseResult<StudentApplicationDto>.Success(entity, _localizer["RETRIEVED_SUCCESSFULLY"]);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }

}