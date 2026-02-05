using GradeX.Domain.Entities.Teachers;

namespace GradeX.Domain.Entities.School
{
    public class JobAdvertisement : BaseAuditableEntity
    {
        public string? Name { get; set; }
        public string? NameEn { get; set; }
        public QualificationType QualificationType { get; set; } //نوع الوظيفة
        public Guid? MaterialId { get; set; }
        public virtual Material? Material { get; set; } //التخصص
        public string? JobDescription { get; set; }
        public string? JobDescriptionEn { get; set; }
        public string? JobResponsibilities { get; set; }
        public string? JobResponsibilitiesEn { get; set; }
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
        public Guid? LKAdministrativePositionId { get; set; }
        public virtual LKAdministrativePosition? LKAdministrativePosition { get; set; }
        public Guid? LKTeacherLevelId { get; set; }
        public virtual LKTeacherLevel? LKTeacherLevel { get; set; }
        public virtual ICollection<JobAdvertismentTechnicalSkills> JobAdvertismentTechnicalSkills { get; set; } = new HashSet<JobAdvertismentTechnicalSkills>();
        public virtual ICollection<JobAdvertismentPersonalSkills> JobAdvertismentPersonalSkills { get; set; } = new HashSet<JobAdvertismentPersonalSkills>();
        public virtual ICollection<JobAdvertismentMaterial> JobAdvertismentMaterials { get; set; } = new HashSet<JobAdvertismentMaterial>(); //المواد الي هيدرسها
        public virtual ICollection<JobAdvertisementCountry>? JobAdvertisementCountries { get; set; } = new HashSet<JobAdvertisementCountry>(); //لتحديد الجنسيات
        public virtual ICollection<JobAdvertisementQualification> JobAdvertisementQualifications { get; set; } = new HashSet<JobAdvertisementQualification>(); //المؤهل الدراسي
        public virtual ICollection<JobAdvertisementSchoolStage> JobAdvertisementSchoolStage { get; set; } = new HashSet<JobAdvertisementSchoolStage>();
        public virtual ICollection<JobAdvertisementLanguage> JobAdvertisementLanguages { get; set; } = new HashSet<JobAdvertisementLanguage>(); // اللغات
        public virtual ICollection<JobAdvertisementJobBenefit> JobAdvertisementLKJobBenefit { get; set; } = new HashSet<JobAdvertisementJobBenefit>(); //المزايا
        public virtual ICollection<ApplicationsJobAdvertisement> ApplicationsJobAdvertisements { get; set; } = new HashSet<ApplicationsJobAdvertisement>(); //المزايا
        public virtual ICollection<Interview> Interviews { get; set; } = new HashSet<Interview>(); 
        public Guid SchoolBranchesId { get; set; }
        public virtual SchoolBranches SchoolBranches { get; set; }
        public virtual ICollection<TeacherFavoriteJobAdvertisement> TeacherFavoriteJobAdvertisements { get; set; } = new HashSet<TeacherFavoriteJobAdvertisement>();
        public virtual ICollection<TeacherApplicationJob> TeacherApplicationJobs { get; set; } = new HashSet<TeacherApplicationJob>();
    }
}
