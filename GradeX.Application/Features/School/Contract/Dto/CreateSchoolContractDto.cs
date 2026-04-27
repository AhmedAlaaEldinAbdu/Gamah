namespace GradeX.Application.Features.School.Contract.Dto
{
    public class CreateSchoolContractDto
    {
        public Guid SchoolBranchId { get; set; }

        public Description Description { get; set; } //الوصف
        public string CommercialRegister { get; set; } //السجل التجاري
        public string TaxNumber { get; set; } //الرقم الضريبي
        public string NationalAddress { get; set; } //العنوان الوطني المختصر

        public string RepresentativeName { get; set; } //اسم الممثل
        public string RepresentativePosition { get; set; } //صفة الممثل
        public IFormFile? RepresentativeDocument { get; set; } //مستند الصفة

        public IdentityType IdentityType { get; set; } //نوع الهوية
        public string MobileNumber { get; set; } //رقم الهاتف
        public string? PhoneNumber { get; set; } // الجوال
        public string? Email { get; set; }

        public Guid NationalityId { get; set; }
        public decimal? AdministrativeFees { get; set; } //الرسوم الادارية
        public decimal? ValueAddedtax { get; set; } // ضريبة القيمة المضافة

        public virtual ICollection<CreateSchoolContractWithdrawalPeriodsDto> WithdrawalPeriods { get; set; } = new HashSet<CreateSchoolContractWithdrawalPeriodsDto>();
    }
    public class CreateSchoolContractWithdrawalPeriodsDto
    {
        public Semester Semester { get; set; } // الفصل الدراسي
        public string WithdrawalPeriodText { get; set; } //فترة العدول
        public decimal AdminFeeDiscountPercentage { get; set; } // نسبة خصم الرسوم الإدارية
        public decimal TotalFees { get; set; }// إجمالي الرسوم
        public WithdrawalTime WithdrawalTime { get; set; } //فترة العدول قبل او بعد بداية الفصل الدراسي
    }
}
