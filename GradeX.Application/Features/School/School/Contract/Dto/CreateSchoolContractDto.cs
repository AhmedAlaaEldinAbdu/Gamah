namespace GradeX.Application.Features.School.School.Contract.Dto
{
    public class CreateSchoolContractDto
    {
        public Guid SchoolId { get; set; }

        public Guid InvoiceId { get; set; }

        public Guid ParentId { get; set; }

        public Guid StudentId { get; set; }

        public Description Description { get; set; } //الوصف
        public string CommercialRegister { get; set; } //السجل التجاري
        public string TaxNumber { get; set; } //الرقم الضريبي
        public string NationalAddress { get; set; } //العنوان الوطني المختصر

        public string RepresentativeName { get; set; } //اسم الممثل
        public string RepresentativePosition { get; set; } //صفة الممثل
        public string RepresentativeDocument { get; set; } //مستند الصفة

        public virtual ICollection<CreateSchoolContractWithdrawalPeriodsDto> WithdrawalPeriods { get; set; } = new HashSet<CreateSchoolContractWithdrawalPeriodsDto>();

        public bool IsSigned { get; set; }
        public DateTime? SignedAt { get; set; }
    }
    public class CreateSchoolContractWithdrawalPeriodsDto
    {
        public string Semester { get; set; } // الفصل الدراسي
        public string WithdrawalPeriodText { get; set; } //فترة العدول
        public decimal AdminFeeDiscountPercentage { get; set; } // نسبة خصم الرسوم الإدارية
        public decimal TotalFees { get; set; }// إجمالي الرسوم
        public WithdrawalTime WithdrawalTime { get; set; } //فترة العدول قبل او بعد بداية الفصل الدراسي
    }
}
