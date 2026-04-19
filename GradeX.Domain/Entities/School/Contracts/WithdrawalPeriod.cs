namespace GradeX.Domain.Entities.School.Contracts
{
    public class WithdrawalPeriod : BaseAuditableEntity
    {
        public Semester Semester { get; set; } // الفصل الدراسي
        public string WithdrawalPeriodText { get; set; } //فترة العدول
        public decimal AdminFeeDiscountPercentage { get; set; } // نسبة خصم الرسوم الإدارية
        public decimal TotalFees { get; set; }// إجمالي الرسوم
        public WithdrawalTime WithdrawalTime { get; set; } //فترة العدول قبل او بعد بداية الفصل الدراسي

        public Guid SchoolContractId { get; set; }
        public virtual SchoolContract SchoolContract { get; set; }
    }
}