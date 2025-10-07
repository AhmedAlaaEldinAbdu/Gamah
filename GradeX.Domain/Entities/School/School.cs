namespace GradeX.Domain.Entities.School
{
    public class School : BaseAuditableEntity
    {
        public string Name { get; set; }
        public Guid AcademicSubSystemId { get; set; }
        public virtual Education.AcademicSubSystem AcademicSubSystem { get; set; }
        public DateTime FoundingDate { get; set; }
        public string About { get; set; }
        public string Services { get; set; }
        public string? NumberOfStudents { get; set; }
        public string? NumberOfTeachers { get; set; }
        public bool IsCurrentSystem { get; set; }
        public virtual ICollection<LicensesAttachment> LicensesAttachments { get; set; } = new List<LicensesAttachment>();
        public int ApplicationFeaturesId { get; set; }
        public virtual LKApplicationFeatures LKApplicationFeatures { get; set; }
        public virtual FinancialData FinancialData { get; set; }
        public string email { get; set; }
        public string WebSite { get; set; }
        public string phoneNumber { get; set; }
        public string LandlineNumber { get; set; }
        public string CommunicationOfficer { get; set; }
        public string Neighborhood { get; set; }
        public string Region { get; set; }
        public SchoolStatus SchoolStatus { get; set; }
        public bool OtherBranches { get; set; }
        public virtual ICollection<SchoolBranches> SchoolBranches { get; set; } = new List<SchoolBranches>();
        public virtual ICollection<Facilities> Facilities { get; set; } = new List<Facilities>();
    }
}
