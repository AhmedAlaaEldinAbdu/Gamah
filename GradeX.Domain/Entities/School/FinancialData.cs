namespace GradeX.Domain.Entities.School
{
    public class FinancialData : BaseAuditableEntity
    {
        public string BankName { get; set; }
        public string IBAN { get; set; }
        public string AccountNumber { get; set; }
        public Guid SchoolId { get; set; }
        public virtual School School { get; set; }
    }
}
