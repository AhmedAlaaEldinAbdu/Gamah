namespace GradeX.Application.Features.Notifications.MarkAsRead
{
    public class MarkAsReadQuery : IRequest<TeacherResponseResult<Guid>>
    {
        public Guid NotificationId  { get; set; }

    }
}
