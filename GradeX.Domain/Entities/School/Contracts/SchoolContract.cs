using GradeX.Domain.Entities.Parents;

namespace GradeX.Domain.Entities.School.Contracts
{
    public class SchoolContract : BaseAuditableEntity
    {
        public Guid SchoolId { get; set; }
        public virtual School School { get; set; }

        public Guid InvoiceId { get; set; }
        public virtual Invoice.Invoice Invoice { get; set; }

        public Guid ParentId { get; set; }
        public virtual Parent Parent { get; set; }

        public Guid StudentId { get; set; }
        public virtual Student Student { get; set; }

        public Description Description { get; set; } //الوصف
        public string CommercialRegister { get; set; } //السجل التجاري
        public string TaxNumber { get; set; } //الرقم الضريبي
        public string NationalAddress { get; set; } //العنوان الوطني المختصر

        public string RepresentativeName { get; set; } //اسم الممثل
        public string RepresentativePosition { get; set; } //صفة الممثل
        public string RepresentativeDocument { get; set; } //مستند الصفة

        public virtual ICollection<WithdrawalPeriod> WithdrawalPeriods { get; set; } = new HashSet<WithdrawalPeriod>();

        public bool IsSigned { get; set; }
        public DateTime? SignedAt { get; set; }
    }
}
