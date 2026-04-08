namespace GradeX.Application.Features.Notifications.DeleteNotification
{
    public class DeleteNotificationQuery : IRequest<TeacherResponseResult<Guid>>
    {
        public Guid NotificationId { get; set; }
    }
}
