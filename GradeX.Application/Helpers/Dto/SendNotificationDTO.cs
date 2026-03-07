using FirebaseAdmin.Messaging;

namespace GradeX.Application.Helpers.Dto
{
    public class SendNotificationDTO
    {
        public string? Title { get; set; }
        public string? Body { get; set; }
        public string? Target1 { get; set; }
        public string? Target2 { get; set; }
        public NotificationSources Source { get; set; }
        public string? CorrelationId { get; set; }
        public Priority? Priority { get; set; }
        public long TTLInSeconds {  get; set; }
    }
}
