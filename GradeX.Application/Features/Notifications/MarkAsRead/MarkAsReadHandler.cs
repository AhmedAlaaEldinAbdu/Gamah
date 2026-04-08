using GradeX.Domain.Entities.Notifications;

namespace GradeX.Application.Features.Notifications.MarkAsRead
{
    public class MarkAsReadHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer, ICurrentUser currentUser) : IRequestHandler<MarkAsReadQuery, TeacherResponseResult<Guid>>
    {


        public async Task<TeacherResponseResult<Guid>> Handle(MarkAsReadQuery request, CancellationToken cancellationToken)
        {
            var UserId = currentUser.Id.ToString();
            await _unitOfWork.Repository<Notification>().UpdateAsync(
              n => n.Id == request.NotificationId && n.UserId == UserId,
              s => s.SetProperty(n => n.IsRead, true)
              .SetProperty(n => n.LastModified, DateTime.UtcNow)
              .SetProperty(n => n.LastModifiedById,Guid.Parse(UserId) )
              );

          
            return TeacherResponseResult<Guid>.Success(request.NotificationId, _localizer["MARKED_SUCCESSFULLY"]);
        }
    }

}