using GradeX.Domain.Enums;

namespace GradeX.Application.Features.School.JobAdvertisment.Dto
{
    public class JobAdvertismentDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public Guid SchoolBranchId { get; set; }
        public string SchoolName { get; set; }
        public QualificationType QualificationType { get; set; } //نوع الوظيفة
        public Guid MaterialId { get; set; } //التخصص
        public string MaterialNameAr { get; set; }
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
        public Guid LKAdministrativePositionId { get; set; }
        public string LKAdministrativePositionNameAr { get; set; }
        public string LKAdministrativePositionNameEn { get; set; }
        public Guid LKTeacherLevelId { get; set; }
        public string LKTeacherLevelNameAr { get; set; }
        public string LKTeacherLevelNameEn { get; set; }
        public ICollection<JobAdvertismentTechnicalSkillsDto> JobAdvertismentTechnicalSkillsDto { get; set; } = new List<JobAdvertismentTechnicalSkillsDto>();
        public ICollection<JobAdvertismentPersonalSkillsDto> JobAdvertismentPersonalSkillsDto { get; set; } = new List<JobAdvertismentPersonalSkillsDto>();
        public ICollection<JobAdvertisementGradeDto> JobAdvertisementGradeDto { get; set; } = new List<JobAdvertisementGradeDto>();
        public ICollection<JobAdvertismentMaterialDto> JobAdvertismentMaterialDto { get; set; } = new List<JobAdvertismentMaterialDto>();
        public ICollection<JobAdvertisementCountryDto>? JobAdvertisementCountryDto { get; set; } = new List<JobAdvertisementCountryDto>();
        public ICollection<JobAdvertisementQualificationDto> JobAdvertisementQualificationDto { get; set; } = new List<JobAdvertisementQualificationDto>();
        public ICollection<JobAdvertisementSchoolStageDto> JobAdvertisementSchoolStageDto { get; set; } = new List<JobAdvertisementSchoolStageDto>();
        public ICollection<JobAdvertisementLanguageDto> JobAdvertisementLanguageDto { get; set; } = new List<JobAdvertisementLanguageDto>();
        public ICollection<JobAdvertisementJobBenefitDto> JobAdvertisementJobBenefitDto { get; set; } = new List<JobAdvertisementJobBenefitDto>();
    }

    public class JobAdvertismentTechnicalSkillsDto
    {
        public Guid Id { get; set; }
        public Guid TechnicalAppId { get; set; }
        public string TechnicalAppName { get; set; }
    }
    public class JobAdvertismentPersonalSkillsDto
    {
        public Guid Id { get; set; }
        public Guid PersonalSkillId { get; set; }
        public string PersonalSkillName { get; set; }
    }
    public class JobAdvertisementGradeDto
    {
        public Guid Id { get; set; }
        public Guid GradeId { get; set; }
        public string GradeNameAr { get; set; }
        public string GradeNameEn { get; set; }
    }
    public class JobAdvertismentMaterialDto
    {
        public Guid Id { get; set; }
        public Guid MaterialId { get; set; }
        public string MaterialNameAr { get; set; }
    }
    public class JobAdvertisementCountryDto
    {
        public Guid Id { get; set; }
        public Guid LKCountryId { get; set; }
        public string LKCountryNameAr { get; set; }
        public string LKCountryNameEn { get; set; }
    }
    public class JobAdvertisementQualificationDto
    {
        public Guid Id { get; set; }
        public Guid LKQualificationId { get; set; }
        public string LKQualificationNameAr { get; set; }
        public string LKQualificationNameEn { get; set; }
    }
    public class JobAdvertisementSchoolStageDto
    {
        public Guid Id { get; set; }
        public Guid LKSchoolStageId { get; set; }
        public string LKSchoolStageNameAr { get; set; }
        public string LKSchoolStageNameEn { get; set; }
    }
    public class JobAdvertisementLanguageDto
    {
        public Guid Id { get; set; }
        public Guid LKLanguageId { get; set; }
        public string LKLanguageNameAr { get; set; }
        public string LKLanguageNameEn { get; set; }
        public Guid LKLanguageLevelId { get; set; }
        public string LKLanguageLevelNameAr { get; set; }
        public string LKLanguageLevelNameEn { get; set; }
    }
    public class JobAdvertisementJobBenefitDto
    {
        public Guid Id { get; set; }
        public Guid LKJobBenefitId { get; set; }
        public string LKJobBenefitNameAr { get; set; }
        public string LKJobBenefitNameEn { get; set; }
    }
}
