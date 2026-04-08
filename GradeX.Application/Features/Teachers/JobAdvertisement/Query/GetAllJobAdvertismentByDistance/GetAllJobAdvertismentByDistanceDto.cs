namespace GradeX.Application.Features.Teachers.JobAdvertisement.Query.GetAllJobAdvertismentByDistance
{
    public class GetAllJobAdvertismentByDistanceDto 
    {
        public bool IsFavorite { get; set; }
        public Guid SchoolBranchId { get; set; }
        public string SchoolName { get; set; }
        public SchoolGender SchoolGender { get; set; }
        public virtual ICollection<GetJobAdvertismentByDistanceSubAcadmicSystemDto> SubAcadmicSystems { get; set; } = new List<GetJobAdvertismentByDistanceSubAcadmicSystemDto>();
        public string City { get; set; }
        public string? CodeSchoolCity { get; set; }
        public string Neighborhood { get; set; }
        public string Region { get; set; }
        public string Street { get; set; }
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
        public string? Address { get; set; } //Full address
        public double DistanceKm { get; set; }
        public ICollection<GetAllJobAdvertismentByBranchSchoolAttachmentDto> SchoolImageAttacments { get; set; } = new List<GetAllJobAdvertismentByBranchSchoolAttachmentDto>();
        public virtual ICollection<GetAllJobAdvertismentByBranchDto> JobAdvertisments { get; set; } = new List<GetAllJobAdvertismentByBranchDto>();
    }
    public class GetJobAdvertismentByDistanceSubAcadmicSystemDto
    {
        public Guid SubAcadmicSystemId { get; set; }
        public string Name { get; set; } 
    }

    public class GetAllJobAdvertismentByBranchDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public QualificationType QualificationType { get; set; } //نوع الوظيفة
        public Guid? MaterialId { get; set; } //التخصص
        public string MaterialName { get; set; }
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
        public string LKAdministrativePositionName { get; set; }
        public Guid LKTeacherLevelId { get; set; }
        public Guid? FavoriteId { get; set; }
        public string LKTeacherLevelName { get; set; }
        public ICollection<GetAllJobAdvertismentTechnicalSkillsByDistanceDto> JobAdvertismentTechnicalSkillsDto { get; set; } = new List<GetAllJobAdvertismentTechnicalSkillsByDistanceDto>();
        public ICollection<GetAllJobAdvertismentPersonalSkillsByDistanceDto> JobAdvertismentPersonalSkillsDto { get; set; } = new List<GetAllJobAdvertismentPersonalSkillsByDistanceDto>();
        public ICollection<GetAllJobAdvertismentMaterialByDistanceDto> JobAdvertismentMaterialDto { get; set; } = new List<GetAllJobAdvertismentMaterialByDistanceDto>();
        public ICollection<GetAllJobAdvertisementCountryByDistanceDto>? JobAdvertisementCountryDto { get; set; } = new List<GetAllJobAdvertisementCountryByDistanceDto>();
        public ICollection<GetAllJobAdvertisementQualificationByDistanceDto> JobAdvertisementQualificationDto { get; set; } = new List<GetAllJobAdvertisementQualificationByDistanceDto>();
        public ICollection<GetAllJobAdvertisementSchoolStageByDistanceDto> JobAdvertisementSchoolStageDto { get; set; } = new List<GetAllJobAdvertisementSchoolStageByDistanceDto>();
        public ICollection<GetAllJobAdvertisementLanguageByDistanceDto> JobAdvertisementLanguageDto { get; set; } = new List<GetAllJobAdvertisementLanguageByDistanceDto>();
        public ICollection<GetAllJobAdvertisementJobBenefitByDistanceDto> JobAdvertisementJobBenefitDto { get; set; } = new List<GetAllJobAdvertisementJobBenefitByDistanceDto>();
    }
    public class GetAllJobAdvertismentByBranchSchoolAttachmentDto
    {
        public Guid Id { get; set; }
        public string AttachmentFile { get; set; }
    }
    public class GetAllJobAdvertismentTechnicalSkillsByDistanceDto
    {
        public Guid TechnicalAppId { get; set; }
        public string TechnicalAppName { get; set; }
    }
    public class GetAllJobAdvertismentPersonalSkillsByDistanceDto
    {
        public Guid PersonalSkillId { get; set; }
        public string PersonalSkillName { get; set; }
    }
    public class GetAllJobAdvertismentMaterialByDistanceDto
    {
        public Guid MaterialId { get; set; }
        public string MaterialName { get; set; }
    }
    public class GetAllJobAdvertisementCountryByDistanceDto
    {
        public Guid LKCountryId { get; set; }
        public string LKCountryName { get; set; }
    }
    public class GetAllJobAdvertisementQualificationByDistanceDto
    {
        public Guid LKQualificationId { get; set; }
        public string LKQualificationName { get; set; }
    }
    public class GetAllJobAdvertisementSchoolStageByDistanceDto
    {
        public Guid LKSchoolStageId { get; set; }
        public string LKSchoolStageName { get; set; }
    }
    public class GetAllJobAdvertisementLanguageByDistanceDto
    {
        public Guid LKLanguageId { get; set; }
        public string LKLanguageName { get; set; }
        public Guid LKLanguageLevelId { get; set; }
        public string LKLanguageLevelName { get; set; }
    }
    public class GetAllJobAdvertisementJobBenefitByDistanceDto
    {
        public Guid LKJobBenefitId { get; set; }
        public string LKJobBenefitName { get; set; }
    }
}
