namespace GradeX.Application.Features.Notifications.RegisterDeviceToken
{
    public class RegisterDeviceTokenQuery : IRequest<TeacherResponseResult<RegisterDeviceTokenQuery>>

    {
        public string FcmToken { get; set; }// like "fcm_device_token_abcdefg"
        public Platform DeviceType { get; set; } // like Platform.Android
    }
}
