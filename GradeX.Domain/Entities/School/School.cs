using GradeX.Domain.Entities.School.Contracts;

namespace GradeX.Domain.Entities.School
{
    public class School : BaseAuditableEntity
    {
        public string NameAr { get; set; }
        public string? NameEn { get; set; }
        //  public Guid AcademicSystemId { get; set; }
        //   public virtual Education.AcademicSystem AcademicSystem { get; set; }
        public DateTime FoundingDate { get; set; }
        public string? Description { get; set; }
        public string Services { get; set; }
        public int? NumberOfStudents { get; set; }
        public int? NumberOfTeachers { get; set; }
        public bool IsCurrentSystem { get; set; }
        public virtual FinancialData FinancialData { get; set; }
        public string Email { get; set; }
        public string? WebSite { get; set; }
        public string PhoneNumber { get; set; }
        public string LandlineNumber { get; set; }
        public string CommunicationOfficer { get; set; }
        public SchoolStatus SchoolStatus { get; set; }
        public SchoolGender SchoolGender { get; set; }
        public string? RejectionReason { get; set; }
        public bool OtherBranches { get; set; }
        public virtual ICollection<LicensesAttachment> LicensesAttachments { get; set; } = new HashSet<LicensesAttachment>();
        public virtual ICollection<SchoolApplicationFeature>? SchoolApplicationFeatures { get; set; } = new HashSet<SchoolApplicationFeature>();
        public virtual ICollection<SchoolBranches> SchoolBranches { get; set; } = new HashSet<SchoolBranches>();
        public virtual ICollection<LKFacilities> Facilities { get; set; } = new HashSet<LKFacilities>();
        public virtual ICollection<SchoolStage> SchoolStages { get; set; } = new HashSet<SchoolStage>();
        public virtual ICollection<AcademicSystemSchool> AcademicSystemSchools { get; set; } = new HashSet<AcademicSystemSchool>();
        public virtual ICollection<AcademicSubSystemSchool> AcademicSubSystemSchools { get; set; } = new HashSet<AcademicSubSystemSchool>();

        public virtual SchoolUpdateRequest? SchoolUpdateRequest { get; set; }

        public virtual ICollection<SchoolContract> SchoolContracts { get; set; } = new HashSet<SchoolContract>();
    }
}
