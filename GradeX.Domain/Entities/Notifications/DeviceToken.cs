using GradeX.Domain.Entities.UserManagement;

namespace GradeX.Domain.Entities.Notifications
{
    public class DeviceToken : BaseAuditableEntity
    {
        public string? UserId { get; set; }// like "user_12345"
        public string? Token { get; set; }// like "fcm_device_token_abcdefg"
        public Platform Platform { get; set; } // like Platform.Android
        public bool IsActive { get; set; } = true;// like true or false
        public DateTime LastActiveAt { get; set; }// like DateTime.UtcNow

        // Navigation property
        public virtual ApplicationUser? User { get; set; }
    }
}
