using GradeX.Domain.Entities.Notifications;

namespace GradeX.Application.Features.Notifications.DeleteNotification
{
    public class DeleteNotificationHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer, ICurrentUser currentUser) : IRequestHandler<DeleteNotificationQuery, TeacherResponseResult<Guid>>
    {


        public async Task<TeacherResponseResult<Guid>> Handle(DeleteNotificationQuery request, CancellationToken cancellationToken)
        {
            var UserId = currentUser.Id.ToString();
            await _unitOfWork.Repository<Notification>().DeleteAsync(n => n.Id == request.NotificationId && n.UserId == UserId);


            return TeacherResponseResult<Guid>.Success(request.NotificationId, _localizer["DELETED_SUCCESSFULLY"]);
        }
    }

}