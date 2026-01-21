using GradeX.Application.Common.Response.Exceptions;
using GradeX.Application.Features.Teachers.Dto;
using GradeX.Domain.Entities.UserManagement;
using Microsoft.AspNetCore.Identity;

namespace GradeX.Application.Features.Teachers.Query.GetById
{
    public class GetTeacherByIdMobileHandler(
        UserManager<ApplicationUser> userManager,
        IUnitOfWork unitOfWork,
        ICurrentUser currentUser)
        : IRequestHandler<GetTeacherByIdMobileQuery, TeacherResponseResult<GetTeacherByIdDto>>
    {
        public async Task<TeacherResponseResult<GetTeacherByIdDto>> Handle(
            GetTeacherByIdMobileQuery request,
            CancellationToken cancellationToken)
        {
            try
            {
                var lang = request.Language?.ToLower() ?? "ar";

                var entity = unitOfWork.Repository<Domain.Entities.Teachers.Teacher>()
                    .GetAllAsNoTracking(x => x.UserId == request.UserId)
                    .Select(x => new GetTeacherByIdDto
                    {
                        TeacherId = x.Id,
                        UserId = x.UserId,
                        FullName = x.User.FullName ?? string.Empty,
                        CountryCode = x.User.CountryCode ?? "",
                        PhoneNumber = x.User.PhoneNumber ?? "",
                        Email = x.User.Email ?? "",
                        appLanguage = x.User.appLanguage,
                        UserType = x.User.userType,
                        BuildingNumber = x.User.BuildingNumber,
                        CityId = x.User.CityId,
                        CityName = x.User.City == null ? "" : (lang == "en" ? x.User.City.EnglishName : x.User.City.ArabicName),
                        RegionId = x.User.RegionId,
                        RegionName = x.User.Region == null ? "" : (lang == "en" ? x.User.Region.EnglishName : x.User.Region.ArabicName),
                        LKCountryId = x.User.LKCountryId,
                        CountryName = x.User.lKCountries == null ? "" : (lang == "en" ? x.User.lKCountries.EnglishName : x.User.lKCountries.ArabicName),
                        DistrictName = x.User.DistrictName ?? "",
                        Latitude = x.User.Latitude,
                        Longitude = x.User.Longitude,
                        LocationUrl = x.User.LocationUrl ?? null,
                        StreetName = x.User.StreetName,
                        PhoneNumberConfirmed = x.User.PhoneNumberConfirmed,
                        Token = "",
                        PictureProfilePath = x.PictureProfilePath,
                        BerthDate = x.BerthDate,
                        Job = x.Job,
                        NationalityId = x.NationalityId,
                        NationalityName = x.Nationality == null ? "" : (lang == "en" ? x.Nationality.EnglishName : x.Nationality.ArabicName),
                        Indrodaction = x.Indrodaction,
                        SocialStatus = x.SocialStatus,
                        IdentityType = x.IdentityType,
                        IdentityNumber = x.IdentityNumber,

                        // Qualifications
                        Qualifications = x.Qualifications.Select(q => new GetTeacherLkQualificationDto
                        {
                            Id = q.Id,
                            LKQualificationId = q.LKQualificationId,
                            GraduationYear = q.GraduationYear,
                            College = q.College ?? "",
                            Specialty = q.Specialty ?? "",
                            QualificationStudyType = q.QualificationStudyType,
                            certificateUrl = q.certificateUrl ?? ""
                        }).ToList(),

                        // Experience
                        Experience = x.Experainces.Select(e => new GetTeacherExperienceDto
                        {
                            Id = e.Id,
                            LKTeacherLevelId = e.LKTeacherLevelId,
                            TeacherLevelName = e.LKTeacherLevel == null ? "" : (lang == "en" ? e.LKTeacherLevel.EnglishName : e.LKTeacherLevel.EnglishName),
                            SchoolName = e.SchoolName ?? "",
                            AcademicSubSystemId = e.AcademicSubSystemId,
                            AcademicSubSystemName = e.AcademicSubSystem == null ? "" : (lang == "en" ? e.AcademicSubSystem.NameEn : e.AcademicSubSystem.NameAr),
                            StartDate = e.StartDate,
                            EndDate = e.IsPresent ? null : e.EndDate,
                            IsPresent = e.IsPresent,
                            Stages = e.ExperainceStages.Select(s => new GetTeacherExperienceStageDto
                            {
                                Id = s.Id,
                                LKSchoolStageId = s.LKSchoolStageId,
                                StageName = s.LKSchoolStage == null ? "" : (lang == "en" ? s.LKSchoolStage.EnglishName : s.LKSchoolStage.ArabicName)
                            }).ToList(),
                            Attachments = e.ExperainceAttachments.Select(a => new GetTeacherExperienceAttachmentDto
                            {
                                Id = a.Id,
                                File = a.FilePath ?? ""
                            }).ToList()
                        }).ToList(),

                        // Languages
                        Languages = x.TeacherLanguages.Select(l => new GetTeacherLanguageDto
                        {
                            Id = l.Id,
                            LKLanguageId = l.LKLanguageId,
                            LKLanguageName = l.LKLanguage == null ? "" : (lang == "en" ? l.LKLanguage.EnglishName : l.LKLanguage.ArabicName),
                            LKLanguageLevelId = l.LKLanguageLevelId,
                            LKLanguageLevelName = l.LKLanguageLevel == null ? "" : (lang == "en" ? l.LKLanguageLevel.EnglishName : l.LKLanguageLevel.ArabicName)
                        }).ToList(),

                        // Courses
                        Courses = x.TrainingCourses.Select(c => new GetTeacherCourseDto
                        {
                            Id = c.Id,
                            Name = c.Name ?? "",
                            ProviderName = c.ProviderName ?? "",
                            StartDate = c.StartDate,
                            EndDate = c.EndDate,
                            CertificateImage = c.CertificateImage ?? ""
                        }).ToList(),

                        ResumeFile = x.ResumeFile,
                        IntroVideo = x.IntroVideo ?? ""
                    })
                    .FirstOrDefault();

                if (entity == null)
                    throw new NotFoundException("Teacher not found");

                return TeacherResponseResult<GetTeacherByIdDto>
                    .Success(entity, "RETRIEVED_SUCCESSFULLY");
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
