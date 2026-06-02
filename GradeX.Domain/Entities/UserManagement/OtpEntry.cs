namespace GradeX.Domain.Entities.UserManagement
{
    public class OtpEntry : BaseAuditableEntity
    {
        public string? Email { get; set; } = string.Empty;
        public string? CountryCode { get; set; }
        public string? phoneNumber { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Salt { get; set; }
        public bool IsUsed { get; set; } = false;
        public DateTime ExpiryTime { get; set; }
        public int FailedAttempts { get; set; }
    }
}
