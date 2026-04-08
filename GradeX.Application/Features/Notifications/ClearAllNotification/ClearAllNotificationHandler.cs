using GradeX.Domain.Entities.Notifications;

namespace GradeX.Application.Features.Notifications.ClearAllNotification
{
    public class ClearAllNotificationHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer, ICurrentUser currentUser) : IRequestHandler<ClearAllNotificationQuery, TeacherResponseResult<Unit>>
    {


        public async Task<TeacherResponseResult<Unit>> Handle(ClearAllNotificationQuery request, CancellationToken cancellationToken)
        {
            var userId = currentUser.Id.ToString();
            await _unitOfWork.Repository<Notification>()
                .DeleteRangeAsync(n => n.UserId == userId);


            return TeacherResponseResult<Unit>.Success(Unit.Value, _localizer["CLEARED_SUCCESSFULLY"]);
        }
    }

}