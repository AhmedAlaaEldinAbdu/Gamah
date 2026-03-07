using GradeX.Application.Helpers.Dto;
using GradeX.Application.Helpers.Interface;

namespace GradeX.Application.Features.Notifications.RegisterDeviceToken
{
    public class RegisterDeviceTokenHandler(IDeviceTokenService _deviceTokenService , IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer, ICurrentUser currentUser) : IRequestHandler<RegisterDeviceTokenQuery, TeacherResponseResult<RegisterDeviceTokenQuery>>
    {


        public async Task<TeacherResponseResult<RegisterDeviceTokenQuery>> Handle(RegisterDeviceTokenQuery request, CancellationToken cancellationToken)
        {
            var response =await _deviceTokenService.RegisterDeviceTokenAsync(new RegisterDeviceTokenRequest { DeviceType = request.DeviceType, FcmToken = request.FcmToken });
                           

            return TeacherResponseResult<RegisterDeviceTokenQuery>.Success(request, _localizer["ADDED_SUCCESSFULLY"]);
        }
    }

}