namespace GradeX.Domain.Entities.UserManagement
{
    public class OtpEntry : BaseAuditableEntity
    {
        public string? Email { get; set; } = string.Empty;
        public string? phoneNumber { get; set; }
        public string Code { get; set; } = string.Empty;
        public bool IsUsed { get; set; } = false;
        public DateTime ExpiryTime { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
