namespace GradeX.Domain.Entities.School
{
    public class School : BaseAuditableEntity
    {
        public string Name { get; set; }
        public Guid AcademicSystemId { get; set; }
        public virtual Education.AcademicSystem AcademicSystem { get; set; }
        public DateTime FoundingDate { get; set; }
        public string? Description { get; set; }
        public string Services { get; set; }
        public int? NumberOfStudents { get; set; }
        public int? NumberOfTeachers { get; set; }
        public bool IsCurrentSystem { get; set; }
        public virtual ICollection<LicensesAttachment> LicensesAttachments { get; set; } = new HashSet<LicensesAttachment>();
        public Guid LKApplicationFeaturesId { get; set; }
        public virtual LKApplicationFeatures LKApplicationFeatures { get; set; }
        public virtual FinancialData FinancialData { get; set; }
        public string Email { get; set; }
        public string? WebSite { get; set; }
        public string PhoneNumber { get; set; }
        public string LandlineNumber { get; set; }
        public string CommunicationOfficer { get; set; }
        public string Neighborhood { get; set; }
        public string Region { get; set; }
        public SchoolStatus SchoolStatus { get; set; }
        public string? RejectionReason { get; set; }
        public bool OtherBranches { get; set; }
        public virtual ICollection<SchoolBranches> SchoolBranches { get; set; } = new HashSet<SchoolBranches>();
        public virtual ICollection<LKFacilities> Facilities { get; set; } = new HashSet<LKFacilities>();
        public virtual SchoolUpdateRequest? SchoolUpdateRequest { get; set; }

    }
}
