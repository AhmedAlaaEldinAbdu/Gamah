using GradeX.Application.Features.Notifications.Dto;

namespace GradeX.Application.Features.Notifications.GetMyNotifications
{
    public class GetMyNotificationsQuery: IRequest<TeacherResponseResult<GetMyNotificationsDto>>
    {
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        public NotificationTypes NotificationType { get; set; }
    }
}
