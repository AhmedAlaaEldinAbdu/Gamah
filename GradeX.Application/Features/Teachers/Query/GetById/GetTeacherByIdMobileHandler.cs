using GradeX.Application.Common.Response.Exceptions;
using GradeX.Application.Features.Teachers.Dto;
using GradeX.Application.Helpers.UploadHelper;

namespace GradeX.Application.Features.Teachers.Query.GetById
{
    public class GetTeacherByIdMobileHandler(
        IUnitOfWork unitOfWork,
        UrlHelperService _urlHelperService)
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
                    .AsSplitQuery()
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
                        PictureProfilePath = _urlHelperService.ToFullUrl(x.PictureProfilePath),
                        BerthDate = x.BerthDate,
                        Job = x.Job,
                        NationalityId = x.NationalityId,
                        NationalityName = x.Nationality == null ? "" : (lang == "en" ? x.Nationality.EnglishName : x.Nationality.ArabicName),
                        Indrodaction = x.Indrodaction,
                        SocialStatus = x.SocialStatus,
                        IdentityType = x.IdentityType,
                        IdentityNumber = x.IdentityNumber,
                        //Materials
                        Materials = x.TeacherMaterials.Select(m => new GetTeacherMaterialDto
                        {
                            Materiald = m.MaterialId,
                            MaterialName = m.Material == null ? "" : (lang == "en" ? m.Material.NameEn ?? "" : m.Material.Name ?? "")
                        }).ToList(),
                        // Qualifications
                        Qualifications = x.Qualifications.Select(q => new GetTeacherLkQualificationDto
                        {
                            Id = q.Id,
                            LKQualificationId = q.LKQualificationId,
                            QualificationName = lang == "en" ? q.LKQualification.EnglishName ?? "" : q.LKQualification.ArabicName ?? "",
                            GraduationYear = q.GraduationYear,
                            CountryUniversityId = q.CountryUniversityId ?? Guid.Empty,
                            CountryUniversityName = q.CountryUniversityId == null ? "" : (lang == "en" ? q.LKCountriesUniversity.EnglishName ?? "" : q.LKCountriesUniversity.ArabicName ?? ""),
                            LKUniversityId = q.LKUniversityId ?? Guid.Empty,
                            UniversityName = q.LKUniversity == null ? "" : (lang == "en" ? q.LKUniversity.EnglishName ?? "" : q.LKUniversity.ArabicName ?? ""),
                            College = q.College ?? "",
                            Specialty = q.Specialty ?? "",
                            QualificationStudyType = q.QualificationStudyType,
                            certificateUrl = _urlHelperService.ToFullUrl(q.certificateUrl ?? "")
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
                                File = _urlHelperService.ToFullUrl(a.FilePath ?? "")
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

                        ResumeFile = _urlHelperService.ToFullUrl(x.ResumeFile),
                        IntroVideo = _urlHelperService.ToFullUrl(x.IntroVideo ?? "")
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
