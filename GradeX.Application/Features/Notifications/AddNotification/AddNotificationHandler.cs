using GradeX.Application.Features.Notifications.RegisterDeviceToken;
using GradeX.Application.Helpers.Dto;
using GradeX.Application.Helpers.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GradeX.Application.Features.Notifications.AddNotification
{
    internal class AddNotificationHandler(IFCMNotificationService _fCMNotificationService, IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer, ICurrentUser currentUser) : IRequestHandler<AddNotificationQuery, TeacherResponseResult<AddNotificationQuery>>
    {


        public async Task<TeacherResponseResult<AddNotificationQuery>> Handle(AddNotificationQuery request, CancellationToken cancellationToken)
        {
            var SendNotificationDTO = new SendNotificationDTO
            {
                CorrelationId = request.CorrelationId,
                Source=request.Source,
                TTLInSeconds=request.TTLInSeconds,
                Body=request.Body,
                Priority=request.Priority,
                Target1=request.Target1,
                Target2=request.Target2,
                Title=request.Title,

            };
            var response = await _fCMNotificationService.SendNotificationAsync(request.UserId,SendNotificationDTO);


            return TeacherResponseResult<AddNotificationQuery>.Success(request, _localizer["ADDED_SUCCESSFULLY"]);
        }
    }

}