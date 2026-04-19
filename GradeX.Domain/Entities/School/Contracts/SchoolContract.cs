namespace GradeX.Domain.Entities.School.Contracts
{
    public class SchoolContract : BaseAuditableEntity
    {
        public Guid SchoolBranchesId { get; set; }
        public virtual SchoolBranches SchoolBranches { get; set; }

        public Description Description { get; set; } //الوصف
        public string CommercialRegister { get; set; } //السجل التجاري
        public string TaxNumber { get; set; } //الرقم الضريبي
        public string NationalAddress { get; set; } //العنوان الوطني المختصر

        public string RepresentativeName { get; set; } //اسم الممثل
        public string RepresentativePosition { get; set; } //صفة الممثل
        public string RepresentativeDocument { get; set; } //مستند الصفة

        public IdentityType IdentityType { get; set; } //نوع الهوية
        public string MobileNumber { get; set; } //رقم الهاتف
        public string? PhoneNumber { get; set; } // الجوال
        public string? Email { get; set; } 

        public Guid NationalityId { get; set; }
        public virtual LKCountries Nationality { get; set; }

        public decimal? AdministrativeFees { get; set; } //الرسوم الادارية
        public decimal? ValueAddedtax { get; set; } // ضريبة القيمة المضافة

        public virtual ICollection<WithdrawalPeriod> WithdrawalPeriods { get; set; } = new HashSet<WithdrawalPeriod>();
    }
}
