using GradeX.Domain.Entities.LookUps;
using GradeX.Domain.Enums;

namespace GradeX.Application.Features.School.JobAdvertisment.Dto
{
    public class CreateJobAdvertismentDto
    {
        public Guid Id { get; set; }
        public QualificationType QualificationType { get; set; } //نوع الوظيفة
        public Guid MaterialId { get; set; } //التخصص
        public string? JobDescription { get; set; }
        public string? JobResponsibilities { get; set; }
        public NoticePeriod NoticePeriod { get; set; }
        public DateTime? NoticePeriodDate { get; set; }
        public DateTime AdvertisementStartDate { get; set; }
        public DateTime AdvertisementEndDate { get; set; }
        public Nationality Nationality { get; set; }
        public Salary Salary { get; set; }
        public int? MinimumSalary { get; set; }
        public int? MaximumSalary { get; set; }
        public TeacherGender TeacherGender { get; set; }
        public int YearsExperience { get; set; }
        public WorkShedule WorkShedule { get; set; } //نوع الدوام
        public TimeSpan WorkStartTime { get; set; }
        public TimeSpan WorkEndTime { get; set; }
        public string TechnicalSkills { get; set; }
        public string PersonalSkills { get; set; }
        public Guid LKAdministrativePositionId { get; set; }
        public Guid LKTeacherLevelId { get; set; }
        public ICollection<CreateJobAdvertisementGradeDto> JobAdvertisementGradeDto { get; set; } = new List<CreateJobAdvertisementGradeDto>();
        public ICollection<CreateJobAdvertismentMaterialDto> JobAdvertismentMaterialDto { get; set; } = new List<CreateJobAdvertismentMaterialDto>();
        public ICollection<CreateJobAdvertisementCountryDto> JobAdvertisementCountryDto { get; set; } = new List<CreateJobAdvertisementCountryDto>();
        public ICollection<CreateJobAdvertisementQualificationDto> JobAdvertisementQualificationDto { get; set; } = new List<CreateJobAdvertisementQualificationDto>();
        public ICollection<CreateJobAdvertisementSchoolStageDto> JobAdvertisementSchoolStageDto { get; set; } = new List<CreateJobAdvertisementSchoolStageDto>();
        public ICollection<CreateJobAdvertisementLanguageDto> JobAdvertisementLanguageDto { get; set; } = new List<CreateJobAdvertisementLanguageDto>();
        public ICollection<CreateJobAdvertisementJobBenefitDto> JobAdvertisementJobBenefitDto { get; set; } = new List<CreateJobAdvertisementJobBenefitDto>();
    }
    public class CreateJobAdvertisementGradeDto
    {
        public Guid GradeId { get; set; }
        public Guid JobAdvertismentId { get; set; }
    }
    public class CreateJobAdvertismentMaterialDto
    {
        public Guid MaterialId { get; set; }
        public Guid JobAdvertismentId { get; set; }
    }
    public class CreateJobAdvertisementCountryDto
    {
        public Guid LKCountryId { get; set; }
        public Guid JobAdvertismentId { get; set; }
    }
    public class CreateJobAdvertisementQualificationDto
    {
        public Guid LKQualificationId { get; set; }
        public Guid JobAdvertismentId { get; set; }
    }
    public class CreateJobAdvertisementSchoolStageDto
    {
        public Guid LKSchoolStageId { get; set; }
        public Guid JobAdvertismentId { get; set; }
    }
    public class CreateJobAdvertisementLanguageDto
    {
        public Guid LKLanguageId { get; set; }
        public Guid LKLanguageLevelId { get; set; }
        public Guid JobAdvertismentId { get; set; }
    }
    public class CreateJobAdvertisementJobBenefitDto
    {
        public Guid LKJobBenefitId { get; set; }
        public Guid JobAdvertismentId { get; set; }
    }
}
