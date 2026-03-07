namespace GradeX.Application.Helpers.Dto
{
    public class RegisterDeviceTokenRequest
    {
        public string? FcmToken { get; set; }// like "fcm_device_token_abcdefg"
        public Platform DeviceType { get; set; } // like Platform.Android
    }
}
