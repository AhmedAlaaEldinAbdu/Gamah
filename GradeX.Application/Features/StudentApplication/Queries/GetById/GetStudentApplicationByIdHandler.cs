
namespace GradeX.Application.Features.StudentApplications.Queries.GetById
{
    public class GetStudentApplicationByIdHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer) : IRequestHandler<GetStudentApplicationByIdQuery, ResponseResult<StudentApplicationDto>>
    {


        public async Task<ResponseResult<StudentApplicationDto>> Handle(GetStudentApplicationByIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var lang = request.Language?.ToLower() ?? "ar";

                var entity = await _unitOfWork.Repository<Domain.Entities.Students.StudentApplication>()
                            .GetAllAsTracking(x => x.Id == request.Id)
                          .Select(x => new StudentApplicationDto
                          {
                              Id = x.Id,
                              StudentId = x.StudentId,
                              DateOfBirth = x.Student.DateOfBirth,
                              InstallmentPlanId = x.InstallmentPlanId,
                              LKSchoolStageId = x.Student.Grade.LKSchoolStageId,
                              LKSchoolStageName = x.Grade.LKSchoolStage != null 
                              ? (lang == "en" ? x.Grade.LKSchoolStage.EnglishName : x.Grade.LKSchoolStage.ArabicName) 
                              : null,
                              SchoolBrancheId = x.SchoolBrancheId,
                              SchoolName = lang == "en" ? x.SchoolBranche.School.NameEn :x.SchoolBranche.School.NameAr,
                              SecondName = x.Student.SecondName,
                              FirstName = x.Student.FirstName,
                              ThirdName = x.Student.ThirdName,
                              FourthName = x.Student.FourthName,
                              GradeId = x.GradeId,
                              GradeName = lang == "en" ? x.Grade.NameEn : x.Grade.NameAr,
                              GuardianName = x.GuardianName,
                              Status = x.Status,
                              StudentPhotoPath = x.StudentPhotoPath,
                              HasPreviousSchool = x.HasPreviousSchool,
                              PreviousSchoolName = x.PreviousSchoolName,
                              GuardianIdentityPath = x.GuardianIdentityPath,
                              lKPaymentMethodId = x.lKPaymentMethodId,
                              EducationalCustodyPath = x.EducationalCustodyPath,
                              Total = x.Total,
                              TuitionFeesId = x.TuitionFeesId,
                              TuitionAmount = x.TuitionFees.TuitionAmount,
                              PaymentMethod = lang == "en" ? x.lKPaymentMethod.EnglishName : x.lKPaymentMethod.ArabicName,
                              VaccinationCertificatePath = x.VaccinationCertificatePath,
                              RelationshipType = x.RelationshipType,
                              LastEducationCertificatePath = x.LastEducationCertificatePath,
                              Services = x.TuitionFees.Services.Select(x => lang == "en" ? x.NameEn : x.NameAr).ToList(),
                              Offers = x.StudentApplicationOffers.Select(o => new StudentOffer
                              {
                                  Id = o.OfferId,
                                  OfferType = o.Offer.OfferType,
                                  Amount = o.Offer.Amount,
                                  Name = lang == "en" ? o.Offer.NameEn :o.Offer.NameAr,
                                  Percentage = o.Offer.Percentage,


                              }).ToList(),
                              PaidServices = x.StudentAspplicationPaidService.Select(s => new StudentPaidService
                              {
                                  Id = s.TuitionFeesPaidServiceId,
                                  Name = lang == "en" ? s.TuitionFeesPaidService.NameEn : s.TuitionFeesPaidService.NameAr,
                                  Amount = s.TuitionFeesPaidService.Amount,

                              }).ToList(),
                              ParentInfo = x.Student.Parent != null ? new StudentParentDto()
                              {
                                  ParentId = x.Student.ParentId,
                                  Email = x.Student.Parent.User.Email,
                                  LKCountryId = x.Student.Parent.User.LKCountryId,
                                  LKCountryName = lang == "en"? x.Student.Parent.User.lKCountries.EnglishName : x.Student.Parent.User.lKCountries.ArabicName,
                                  DistrictName = x.Student.Parent.User.DistrictName,
                                  StreetName = x.Student.Parent.User.StreetName,
                                  BuildingNumber =x.Student.Parent.User.BuildingNumber,
                                  CityId = x.Student.Parent.User.CityId,
                                  CityName = lang == "en"? x.Student.Parent.User.City.EnglishName : x.Student.Parent.User.City.ArabicName,
                              } : null

                          })
                            .FirstOrDefaultAsync(cancellationToken);






                if (entity == null)
                    return ResponseResult<StudentApplicationDto>.Error(_localizer["NOT_FOUND"]);


                return ResponseResult<StudentApplicationDto>.Success(entity, _localizer["RETRIEVED_SUCCESSFULLY"]);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }

}