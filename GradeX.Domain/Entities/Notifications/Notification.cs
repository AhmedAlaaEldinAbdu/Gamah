using GradeX.Domain.Entities.UserManagement;

namespace GradeX.Domain.Entities.Notifications
{
    public class Notification : BaseAuditableEntity
    {
        public string? UserId { get; set; }
        public string? Title { get; set; }
        public string? Body { get; set; }
        public string? Target1 { get; set; }
        public string? Target2 { get; set; }
        public NotificationSources Source { get; set; }
        public string? CorrelationId { get; set; }
        public bool IsRead { get; set; }

        public virtual ApplicationUser? User { get; set; }
    }
}
