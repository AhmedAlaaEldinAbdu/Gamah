namespace GradeX.Application.Features.Notifications.Dto
{
    public class GetMyNotificationsDto : PaginationResultDto
    {
        public List<GetMyNotification> Notifications { get; set; } = new List<GetMyNotification>();
    }
    public class GetMyNotification
    {
        public Guid Id { get; set; }
        public string? UserId { get; set; }
        public string? Title { get; set; }
        public string? Body { get; set; }
        public string? Target1 { get; set; }
        public string? Target2 { get; set; }
        public NotificationSources Source { get; set; }
        public string? CorrelationId { get; set; }
        public bool IsRead { get; set; }
    }
}
