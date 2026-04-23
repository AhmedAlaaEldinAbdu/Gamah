using GradeX.Application.Common.Response.Exceptions;
using GradeX.Application.Features.Teachers.Dto;

namespace GradeX.Application.Features.Teachers.Query.GetById
{
    public class GetTeacherByIdMobileHandler(
        IUnitOfWork unitOfWork,
        UrlHelperService _urlHelperService, ICurrentLanguage _currentLanguage,
        ICurrentUser _currentUser, IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<GetTeacherByIdMobileQuery, TeacherResponseResult<GetTeacherByIdDto>>
    {
        public async Task<TeacherResponseResult<GetTeacherByIdDto>> Handle(
            GetTeacherByIdMobileQuery request,
            CancellationToken cancellationToken)
        {
            try
            {
                string userId;

                if (request.TeacherId.HasValue)
                {
                    var teacherRepo = unitOfWork.Repository<Domain.Entities.Teachers.Teacher>();
                    userId = await teacherRepo
                        .GetAllAsNoTracking(x => x.Id == request.TeacherId.Value)
                        .Select(x => x.UserId)
                        .FirstOrDefaultAsync(cancellationToken);

                    if (userId == null)
                        throw new NotFoundException(_localizer["TEACHER_NOT_FOUND"]);
                }
                else
                {
                    userId = _currentUser.Id.ToString();
                }

                var lang = _currentLanguage.Language;

                var entity = unitOfWork.Repository<Domain.Entities.Teachers.Teacher>()
                    .GetAllAsNoTracking(x => x.UserId == userId)
                    .AsSplitQuery()
                    .Select(x => new GetTeacherByIdDto
                    {
                        TeacherId = x.Id,
                        UserId = x.UserId,
                        FullName = x.User.FullName ?? null,
                        CountryCode = x.User.CountryCode ?? null,
                        PhoneNumber = x.User.PhoneNumber ?? null,
                        Email = x.User.Email ?? null,
                        SchoolBranchId = x.SchoolBrancheId ?? null,
                        SchoolBranchName = x.SchoolBranches == null ? null : lang.Localize(x.SchoolBranches.School.NameAr ?? null, x.SchoolBranches.School.NameEn ?? null),
                        appLanguage = x.User.appLanguage,
                        UserType = x.User.userType,
                        BuildingNumber = x.User.BuildingNumber,
                        CityId = x.User.CityId,
                        CityName = x.User.City == null ? null : lang.Localize(x.User.City.ArabicName, x.User.City.EnglishName),
                        RegionId = x.User.RegionId,
                        RegionName = x.User.Region == null ? null : lang.Localize(x.User.Region.ArabicName, x.User.Region.EnglishName),
                        LKCountryId = x.User.LKCountryId,
                        CountryName = x.User.lKCountries == null ? null : lang.Localize(x.User.lKCountries.ArabicName, x.User.lKCountries.EnglishName),
                        DistrictName = x.User.DistrictName ?? null,
                        Latitude = x.User.Latitude,
                        Longitude = x.User.Longitude,
                        LocationUrl = x.User.LocationUrl ?? null,
                        StreetName = x.User.StreetName,
                        PhoneNumberConfirmed = x.User.PhoneNumberConfirmed,
                        PictureProfilePath = _urlHelperService.ToFullUrl(x.PictureProfilePath) ?? null,
                        BerthDate = x.BerthDate,
                        Job = x.Job,
                        NationalityId = x.NationalityId,
                        NationalityName = x.Nationality == null ? null : lang.Localize(x.Nationality.ArabicName, x.Nationality.EnglishName),
                        Indrodaction = x.Indrodaction,
                        SocialStatus = x.SocialStatus,
                        IdentityType = x.IdentityType,
                        IdentityNumber = x.IdentityNumber,
                        //Materials
                        Materials = x.TeacherMaterials.Select(m => new GetTeacherMaterialDto
                        {
                            Materiald = m.MaterialId,
                            MaterialName = m.Material == null ? null : lang.Localize(m.Material.Name, m.Material.NameEn)
                        }).ToList(),
                        // Qualifications
                        Qualifications = x.Qualifications.Select(q => new GetTeacherLkQualificationDto
                        {
                            Id = q.Id,
                            LKQualificationId = q.LKQualificationId,
                            QualificationName = lang.Localize(q.LKQualification.ArabicName ?? null, q.LKQualification.EnglishName ?? null),
                            GraduationYear = q.GraduationYear,
                            CountryUniversityId = q.CountryUniversityId ?? Guid.Empty,
                            CountryUniversityName = q.CountryUniversityId == null ? null : lang.Localize(q.LKCountriesUniversity.ArabicName, q.LKCountriesUniversity.EnglishName),
                            LKUniversityId = q.LKUniversityId ?? Guid.Empty,
                            UniversityName = q.LKUniversity == null ? null : lang.Localize(q.LKUniversity.ArabicName, q.LKUniversity.EnglishName),
                            College = q.College ?? null,
                            Specialty = q.Specialty ?? null,
                            QualificationStudyType = q.QualificationStudyType,
                            certificateUrl = _urlHelperService.ToFullUrl(q.certificateUrl ?? null)
                        }).ToList(),

                        // Experience
                        Experience = x.Experainces.Select(e => new GetTeacherExperienceDto
                        {
                            Id = e.Id,
                            LKTeacherLevelId = e.LKTeacherLevelId,
                            TeacherLevelName = e.LKTeacherLevel == null ? null : lang.Localize(e.LKTeacherLevel.ArabicName, e.LKTeacherLevel.EnglishName),
                            SchoolName = e.SchoolName ?? null,
                            AcademicSubSystemId = e.AcademicSubSystemId,
                            AcademicSubSystemName = e.AcademicSubSystem == null ? null : lang.Localize(e.AcademicSubSystem.NameAr, e.AcademicSubSystem.NameEn),
                            StartDate = e.StartDate,
                            EndDate = e.IsPresent ? null : e.EndDate,
                            IsPresent = e.IsPresent,
                            Stages = e.ExperainceStages.Select(s => new GetTeacherExperienceStageDto
                            {
                                Id = s.Id,
                                LKSchoolStageId = s.LKSchoolStageId,
                                StageName = s.LKSchoolStage == null ? null : lang.Localize(s.LKSchoolStage.ArabicName, s.LKSchoolStage.EnglishName)
                            }).ToList(),
                            Attachments = e.ExperainceAttachments.Select(a => new GetTeacherExperienceAttachmentDto
                            {
                                Id = a.Id,
                                File = _urlHelperService.ToFullUrl(a.FilePath ?? null)
                            }).ToList()
                        }).ToList(),

                        // Languages
                        Languages = x.TeacherLanguages.Select(l => new GetTeacherLanguageDto
                        {
                            Id = l.Id,
                            LKLanguageId = l.LKLanguageId,
                            LKLanguageName = l.LKLanguage == null ? null : lang.Localize(l.LKLanguage.ArabicName, l.LKLanguage.EnglishName),
                            LKLanguageLevelId = l.LKLanguageLevelId,
                            LKLanguageLevelName = l.LKLanguageLevel == null ? null : lang.Localize(l.LKLanguageLevel.ArabicName, l.LKLanguageLevel.EnglishName)
                        }).ToList(),

                        // Courses
                        Courses = x.TrainingCourses.Select(c => new GetTeacherCourseDto
                        {
                            Id = c.Id,
                            Name = c.Name ?? null,
                            ProviderName = c.ProviderName ?? null,
                            StartDate = c.StartDate,
                            EndDate = c.EndDate,
                            CertificateImage = c.CertificateImage ?? null
                        }).ToList(),

                        ResumeFile = _urlHelperService.ToFullUrl(x.ResumeFile),
                        IntroVideo = _urlHelperService.ToFullUrl(x.IntroVideo ?? null)
                    })
                    .FirstOrDefault();

                if (entity == null)
                    throw new NotFoundException(_localizer["TEACHER_NOT_FOUND"]);

                return TeacherResponseResult<GetTeacherByIdDto>
                    .Success(entity, _localizer["RETRIEVED_SUCCESSFULLY"]);
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
