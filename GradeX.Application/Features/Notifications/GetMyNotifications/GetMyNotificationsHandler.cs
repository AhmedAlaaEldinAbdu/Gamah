using GradeX.Application.Features.Notifications.Dto;
using GradeX.Domain.Entities.Notifications;

namespace GradeX.Application.Features.Notifications.GetMyNotifications
{
    public class GetMyNotificationsHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer, ICurrentUser currentUser) : IRequestHandler<GetMyNotificationsQuery, TeacherResponseResult<GetMyNotificationsDto>>
    {


        public async Task<TeacherResponseResult<GetMyNotificationsDto>> Handle(GetMyNotificationsQuery request, CancellationToken cancellationToken)
        {
            var pagination = new PaginationResultDto();
            var UserId = currentUser.Id.ToString();
            var items = _unitOfWork.Repository<Notification>()
                       .GetAll(x => x.UserId == UserId && request.NotificationType == NotificationTypes.All
                   || (request.NotificationType == NotificationTypes.Read && x.IsRead)
                   || (request.NotificationType == NotificationTypes.Unread && !x.IsRead), request.PageIndex, request.PageSize, ref pagination
                   ,orderBy :x=>x.Created ,descending:true)
                      .Select(x => new GetMyNotification
                      {
                          Id=x.Id,
                          IsRead=x.IsRead,
                          Body=x.Body,
                          CorrelationId=x.CorrelationId,
                          Source=x.Source,
                          Target1=x.Target1,
                          Target2 =x.Target2,
                          Title=x.Title,
                          UserId=x.UserId,
                      

                      })
                        .ToList();





            var response = new GetMyNotificationsDto
            {
                Notifications = items,
                TotalItems = pagination.TotalItems,
                TotalPages = pagination.TotalPages,
                PageIndex = pagination.PageIndex,
                PageSize = pagination.PageSize
            };

            return TeacherResponseResult<GetMyNotificationsDto>.Success(response,_localizer[ "RETRIEVED_SUCCESSFULLY"]);
        }
    }

}
