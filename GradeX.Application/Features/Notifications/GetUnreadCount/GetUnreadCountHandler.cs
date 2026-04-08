using GradeX.Domain.Entities.Notifications;

namespace GradeX.Application.Features.Notifications.GetUnreadCount
{
    public class GetUnreadCountHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer, ICurrentUser currentUser) : IRequestHandler<GetUnreadCountQuery, TeacherResponseResult<int>>
    {

        public async Task<TeacherResponseResult<int>> Handle(GetUnreadCountQuery request, CancellationToken cancellationToken)
        {
            var UserId = currentUser.Id.ToString();
            var items = await _unitOfWork.Repository<Notification>().CountAsync(n => n.UserId == UserId && !n.IsRead);
                      
       
            return TeacherResponseResult<int>.Success(items, _localizer["RETRIEVED_SUCCESSFULLY"]);
        }
    }

}