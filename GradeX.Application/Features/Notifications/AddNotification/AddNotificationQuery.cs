using FirebaseAdmin.Messaging;

namespace GradeX.Application.Features.Notifications.AddNotification
{
    public class AddNotificationQuery : IRequest<TeacherResponseResult<AddNotificationQuery>>
    {
        public string UserId { get; set; }
        public string Title { get; set; }
        public string Body { get; set; }
        public string? Target1 { get; set; }
        public string? Target2 { get; set; }
        public NotificationSources Source { get; set; }
        public string? CorrelationId { get; set; }
        public Priority? Priority { get; set; }
        public long TTLInSeconds { get; set; }
    }
}
