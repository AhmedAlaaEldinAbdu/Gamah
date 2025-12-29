using GradeX.Application.Common.Response.Exceptions;
using GradeX.Application.Features.Teachers.Dto;
using GradeX.Application.Features.Teachers.Query.GetById;
using GradeX.Domain.Entities.UserManagement;
using Microsoft.AspNetCore.Identity;

namespace GradeX.Application.Features.Teachers.Query.GetPersonalDateById
{
    public class GetPersonalDateByIdHandler(UserManager<ApplicationUser> _userManager, IUnitOfWork _unitOfWork, ICurrentUser _currentUser) : IRequestHandler<GetPersonalDateByIdQuery, ResponseResult<GetPersonalDateByIdDto>>
    {


        public async Task<ResponseResult<GetPersonalDateByIdDto>> Handle(GetPersonalDateByIdQuery request, CancellationToken cancellationToken)
        {
            try
            {



                var entity = _unitOfWork.Repository<Domain.Entities.Teachers.Teacher>().GetAllAsTracking(x => x.Id == request.Id)
                                              .Select(x => new GetPersonalDateByIdDto
                                              {
                                                  Id = x.Id,
                                                  PictureProfilePath = x.PictureProfilePath,
                                                  FullName = x.User.FullName,
                                                  personalData = new PersonalDateDto
                                                  {
                                                      CountryCode = x.User.CountryCode,
                                                      PhoneNumber = x.User.PhoneNumber,
                                                      Email = x.User.Email,
                                                      CountryAr = x.User.lKCountries.ArabicName,
                                                      CountryEN = x.User.lKCountries.EnglishName,
                                                      NationalEn = x.Nationality.EnglishName,
                                                      NationalAr = x.Nationality.ArabicName,
                                                      CityAR = x.User.City.ArabicName,
                                                      CityEn = x.User.City.EnglishName,
                                                      RegionAr = x.User.Region.ArabicName,
                                                      RegionEn = x.User.Region.EnglishName,
                                                      CountryOfResidenceAR = x.User.Region.LKCountry.ArabicName,
                                                      CountryOfResidenceEN = x.User.Region.LKCountry.EnglishName,
                                                      BerthDate = x.BerthDate,
                                                      SocialStatus = x.SocialStatus,
                                                      IdentityType = x.IdentityType,
                                                      IdentityNumber = x.IdentityNumber,
                                                      BuildingNumber = x.User.BuildingNumber,
                                                      StreetName = x.User.StreetName,
                                                      DistrictName = x.User.DistrictName,
                                                      Latitude = x.User.Latitude,
                                                      LocationUrl = x.User.LocationUrl,
                                                      Longitude = x.User.Longitude,

                                                  },
                                                  Qualifications = x.LKQualification.Select(x => new QualificationDto
                                                  {
                                                      ArabicName=x.ArabicName,
                                                      EnglishName=x.EnglishName,
                                                      College = x.College,
                                                      GraduationYear = x.GraduationYear,
                                                      Specialty = x.Specialty,
                                                      QualificationStudyType = x.QualificationStudyType,

                                                  }).ToList(),
                                                  Languages = x.TeacherLanguages.Select(x => new LanguageDto
                                                  {
                                                      ArabicName = x.LKLanguage.ArabicName,
                                                      EnglishName = x.LKLanguage.EnglishName,
                                                      LevelArabicName = x.LKLanguageLevel.ArabicName,
                                                      LevelEnglishName = x.LKLanguageLevel.EnglishName,

                                                  }).ToList(),
                                                  TrainingCourses = x.TrainingCourses.Select(x => new TrainingCourseDto
                                                  {
                                                      Name = x.Name,
                                                      ProviderName = x.ProviderName,
                                                      StartDate = x.StartDate,
                                                      EndDate = x.EndDate,

                                                  }).ToList(),
                                                  technicalSkill = new TechnicalSkillDto
                                                  {
                                                      LevelArabicName = x.TechnicalSkill.LKLanguageLevel.ArabicName,
                                                      LevelEnglishName = x.TechnicalSkill.LKLanguageLevel.EnglishName,
                                                      technicalApps = x.TechnicalSkill.TechnicalApps.Select(a => new TechnicalAppDto
                                                      {
                                                          Name = a.Name,
                                                      }).ToList(),
                                                  },
                                                  attachment = new AttachmentDto
                                                  {
                                                      ResumeFile = x.ResumeFile,
                                                      QualificationcertificateUrls = x.LKQualification.Select(x=> x.certificateUrl).ToList(),
                                                      TrainingCoursecertificateUrls=x.TrainingCourses.Select(x=>x.CertificateImage).ToList(),
                                                      
                                                  }









                                              }).FirstOrDefault();




                if (entity == null)
                    throw new NotFoundException("Not Found");


                return ResponseResult<GetPersonalDateByIdDto>.Success(entity, "RETRIEVED_SUCCESSFULLY");
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }

}