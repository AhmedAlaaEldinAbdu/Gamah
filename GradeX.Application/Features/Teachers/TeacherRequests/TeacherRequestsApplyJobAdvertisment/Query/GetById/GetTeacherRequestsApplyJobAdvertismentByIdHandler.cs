using GradeX.Application.Common.Response.Exceptions;
using GradeX.Application.Features.Teachers.TeacherRequests.TeacherRequestsApplyJobAdvertisment.Dto;

namespace GradeX.Application.Features.Teachers.TeacherRequests.TeacherRequestsApplyJobAdvertisment.Query.GetById
{
    internal class GetTeacherRequestsApplyJobAdvertismentByIdHandler(
        IUnitOfWork unitOfWork,
        IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<GetTeacherRequestsApplyJobAdvertismentByIdQuery, ResponseResult<GetTeacherRequestsApplyJobAdvertismentByIdDto>>
    {
        public async Task<ResponseResult<GetTeacherRequestsApplyJobAdvertismentByIdDto>> Handle(
            GetTeacherRequestsApplyJobAdvertismentByIdQuery request,
            CancellationToken cancellationToken)
        {
            try
            {

                var applicationRepo = unitOfWork.Repository<Domain.Entities.School.ApplicationsJobAdvertisement>();

                var entity = await applicationRepo
                .GetAllAsNoTracking(x => x.Id == request.ApplicationJobAdvertismentId)
                .AsSplitQuery()
                .Select(x => new GetTeacherRequestsApplyJobAdvertismentByIdDto
                {
                    // Job Advertisment Info
                    JobAdvertismentId = x.JobAdvertisement.Id,
                    JobAdvertismentNameAr = x.JobAdvertisement.Name ?? null,
                    JobAdvertismentNameEn = x.JobAdvertisement.NameEn ?? null,
                    WorkShedule = x.JobAdvertisement.WorkShedule,

                    // Teacher Basic Info
                    TeacherId = x.Teacher.Id,
                    TeacherFullName = x.Teacher.User.FullName ?? null,
                    Email = x.Teacher.User.Email ?? null,
                    PhoneNumber = x.Teacher.User.PhoneNumber ?? null,
                    BirthDate = x.Teacher.BerthDate,
                    SocialStatus = x.Teacher.SocialStatus,
                    IdentityType = x.Teacher.IdentityType ?? null,
                    NationalIdentityNumber = x.Teacher.IdentityNumber ?? null,
                    Address = x.Teacher.User.StreetName ?? null,

                    NationalityId = x.Teacher.NationalityId,
                    NationalityNameAr = x.Teacher.Nationality == null ? null : x.Teacher.Nationality.ArabicName,
                    NationalityNameEn = x.Teacher.Nationality == null ? null : x.Teacher.Nationality.EnglishName,

                    LkCountryId = x.Teacher.User.LKCountryId,
                    LkCountryNameAr = x.Teacher.User.lKCountries == null ? null : x.Teacher.User.lKCountries.ArabicName,
                    LkCountryNameEn = x.Teacher.User.lKCountries == null ? null : x.Teacher.User.lKCountries.EnglishName,

                    ResumeFile = x.Teacher.ResumeFile ?? null,

                    ExperiencesRaw = x.Teacher.Experainces.Select(e => new ExperienceRawDto
                    {
                        StartDate = e.StartDate,
                        EndDate = e.EndDate,
                        IsPresent = e.IsPresent
                    }).ToList(),

                    Qualifications = x.Teacher.Qualifications.Select(q => new TeacherRequestsApplyJobAdvertismentTeacherLkQualificationDto
                    {
                        Id = q.Id,
                        LKQualificationId = q.LKQualificationId,
                        QualificationNameAr = q.LKQualification == null ? null : q.LKQualification.ArabicName,
                        QualificationNameEn = q.LKQualification == null ? null : q.LKQualification.EnglishName,
                        GraduationYear = q.GraduationYear,
                        CountryUniversityId = q.CountryUniversityId ?? Guid.Empty,
                        CountryUniversityNameAr = q.LKCountriesUniversity == null ? null : q.LKCountriesUniversity.ArabicName,
                        CountryUniversityNameEn = q.LKCountriesUniversity == null ? null : q.LKCountriesUniversity.EnglishName,
                        LKUniversityId = q.LKUniversityId ?? Guid.Empty,
                        UniversityNameAr = q.LKUniversity == null ? null : q.LKUniversity.ArabicName,
                        UniversityNameEn = q.LKUniversity == null ? null : q.LKUniversity.EnglishName,
                        College = q.College ?? null,
                    }).ToList(),

                    Experience = x.Teacher.Experainces.Select(e => new TeacherRequestsApplyJobAdvertismentExperienceDto
                    {
                        Id = e.Id,
                        LKTeacherLevelId = e.LKTeacherLevelId,
                        TeacherLevelNameAr = e.LKTeacherLevel == null ? null : e.LKTeacherLevel.ArabicName,
                        TeacherLevelNameEn = e.LKTeacherLevel == null ? null : e.LKTeacherLevel.EnglishName,
                        SchoolName = e.SchoolName ?? null,
                        StartDate = e.StartDate,
                        EndDate = e.IsPresent ? null : e.EndDate,
                        IsPresent = e.IsPresent,
                        Attachments = e.ExperainceAttachments.Select(a => new TeacherRequestsApplyJobAdvertismentExperienceAttachmentDto
                        {
                            Id = a.Id,
                            File = a.FilePath ?? null
                        }).ToList()
                    }).ToList(),

                    Languages = x.Teacher.TeacherLanguages.Select(l => new TeacherRequestsApplyJobAdvertismentLanguageDto
                    {
                        Id = l.Id,
                        LKLanguageId = l.LKLanguageId,
                        LKLanguageNameAr = l.LKLanguage == null ? null : l.LKLanguage.ArabicName,
                        LKLanguageNameEn = l.LKLanguage == null ? null : l.LKLanguage.EnglishName,
                        LKLanguageLevelId = l.LKLanguageLevelId,
                        LKLanguageLevelNameAr = l.LKLanguageLevel == null ? null : l.LKLanguageLevel.ArabicName,
                        LKLanguageLevelNameEn = l.LKLanguageLevel == null ? null : l.LKLanguageLevel.EnglishName
                    }).ToList(),

                    Courses = x.Teacher.TrainingCourses.Select(c => new TeacherRequestsApplyJobAdvertismenCourseDto
                    {
                        Id = c.Id,
                        Name = c.Name ?? null,
                        ProviderName = c.ProviderName ?? null,
                        StartDate = c.StartDate,
                        EndDate = c.EndDate,
                        CertificateImage = c.CertificateImage ?? null
                    }).ToList(),
                })
                .FirstOrDefaultAsync(cancellationToken);

                if (entity == null)
                    throw new NotFoundException(_localizer["NOT_FOUND"]);

                entity.YearsExperience = entity.ExperiencesRaw.Sum(e =>
                    (int)((e.IsPresent ? DateTime.Now : e.EndDate!.Value) - e.StartDate).TotalDays / 365
                );

                return ResponseResult<GetTeacherRequestsApplyJobAdvertismentByIdDto>
                    .Success(entity, _localizer["RETRIEVED_SUCCESSFULLY"]);
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}