namespace GradeX.Domain.Entities.Students
{
    public class StudentApplication : BaseAuditableEntity
    {
        public StudentApplicationStatus Status { get; set; }
        public Guid StudentId { get; set; }
        public virtual Student Student { get; set; }
        public Guid GradeId { get; set; }
        public virtual Grade Grade { get; set; }
        public Guid TuitionFeesId { get; set; }
        public  virtual TuitionFees TuitionFees { get; set; }

        public Guid SchoolBrancheId { get; set; }
        public  virtual SchoolBranches SchoolBranche { get; set; }
        public Guid lKPaymentMethodId { get; set; }
        public virtual LKPaymentMethod lKPaymentMethod { get; set; }
        public virtual ICollection<StudentApplicationOffer> StudentApplicationOffers { get; set; } = new HashSet<StudentApplicationOffer>();
        public virtual ICollection<StudentApplicationPaidService> StudentAspplicationPaidService { get; set; } = new HashSet<StudentApplicationPaidService>();
        public Guid? InstallmentPlanId { get; set; }
        public virtual InstallmentPlan? InstallmentPlan { get; set; }
        public decimal? Total {  get; set; }

        //بيانات ولي الأمر
        public string? GuardianName { get; set; }
        public RelationshipType? RelationshipType { get; set; }
        public string? EducationalCustodyPath { get; set; }
        public bool HasPreviousSchool { get; set; }
        public string? PreviousSchoolName { get; set; }
        public string? StudentPhotoPath { get; set; }
        public string? GuardianIdentityPath { get; set; }
        public string? VaccinationCertificatePath { get; set; }
        public string? LastEducationCertificatePath { get; set; }
        public string? EditRequest { get; set;  }

        public bool IsSigned { get; set; } = false; //هل تم توقيع العقد
        public DateTime? SignedAt { get; set; } //تاريخ توقيع العقد
        public string? ContractPdfUrl { get; set; }  //رابط ملف العقد بعد التوقيع
        public string? ContractNumber { get; set; }  //رقم العقد بعد التوقيع
    }
}
