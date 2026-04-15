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

        public string AdministrativeFees { get; set; } //الرسوم الادارية
        public string ValueAddedtax { get; set; } // ضريبة القيمة المضافة

        public virtual ICollection<WithdrawalPeriod> WithdrawalPeriods { get; set; } = new HashSet<WithdrawalPeriod>();
    }
}
