using GradeX.Application.Features.Teachers.Dto;

namespace GradeX.Application.Features.Teachers.TeacherRequests.TeacherRequestsApplyJobAdvertisment.Dto
{
    public class GetTeacherRequestsApplyJobAdvertismentByIdDto
    {
        public Guid JobAdvertismentId { get; set; }
        public string JobAdvertismentNameAr { get; set; }
        public string JobAdvertismentNameEn { get; set; }

        public WorkShedule WorkShedule { get; set; } //نوع الدوام

        public Guid TeacherId { get; set; }
        public string TeacherFullName { get; set; }
        public string Email { get; set; }   
        public string PhoneNumber { get; set; }
        public Guid NationalityId { get; set; }
        public string NationalityNameAr { get; set; }
        public string NationalityNameEn { get; set; }
        public Guid LkCountryId { get; set; }
        public string LkCountryNameAr { get; set; }
        public string LkCountryNameEn { get; set; }
        public string NationalIdentityNumber { get; set; }
        public DateTime BirthDate { get; set; }
        public IdentityType IdentityType { get; set; }
        public string Address { get; set; }
        public SocialStatus? SocialStatus { get; set; }

        public int YearsExperience { get; set; }
    }
    public class TeacherRequestsApplyJobAdvertismentTeacherLkQualificationDto
    {
        public Guid Id { get; set; }
        public Guid LKQualificationId { get; set; }
        public string QualificationName { get; set; }
        public Guid CountryUniversityId { get; set; }
        public string CountryUniversityName { get; set; }
        public int GraduationYear { get; set; }
        public Guid LKUniversityId { get; set; }
        public string UniversityName { get; set; }
        public string College { get; set; }
    }
    public class TeacherRequestsApplyJobAdvertismenCourseDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string ProviderName { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
    }
    public class TeacherRequestsApplyJobAdvertismentExperienceDto
    {
        public Guid Id { get; set; }
        public Guid? LKTeacherLevelId { get; set; }
        public string? TeacherLevelName { get; set; }
        public string SchoolName { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public bool IsPresent { get; set; }
    }
    public class TeacherRequestsApplyJobAdvertismentLanguageDto
    {
        public Guid Id { get; set; }
        public Guid LKLanguageId { get; set; }
        public string LKLanguageName { get; set; }
        public Guid LKLanguageLevelId { get; set; }
        public string LKLanguageLevelName { get; set; }
    }
}
