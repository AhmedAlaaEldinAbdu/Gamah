using GradeX.Domain.Entities.Notifications;

namespace GradeX.Application.Features.Notifications.MarkAllAsRead
{
    public class MarkAllAsReadHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer, ICurrentUser currentUser) : IRequestHandler<MarkAllAsReadQuery, TeacherResponseResult<Unit>>
    {


        public async Task<TeacherResponseResult<Unit>> Handle(MarkAllAsReadQuery request, CancellationToken cancellationToken)
        {
            var UserId = currentUser.Id;
            var userId = UserId.ToString();
            await _unitOfWork.Repository<Notification>()
               .UpdateRangeAsync(
              n => n.UserId == userId && !n.IsRead,
               s => s.SetProperty(n => n.IsRead, true)
               .SetProperty(n => n.LastModified, DateTime.UtcNow)
               .SetProperty(n => n.LastModifiedById, UserId)
               );


            return TeacherResponseResult<Unit>.Success(Unit.Value,_localizer[ "MARKED_SUCCESSFULLY"]);
        }
    }

}