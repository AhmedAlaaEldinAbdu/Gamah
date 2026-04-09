using Ardalis.Result;

namespace GradeX.Application.Helpers
{
    public interface IOTPService
    {
        Task<string> OtpForPhoneAsync(string phonenumber, string CountryCode);
        Task<Result<ApplicationUser>> OtpConsumptionAsync(string phone, string CountryCode, string otp);
        Task<Result<ApplicationUser>> ResendOtpAsync(string phone, string CountryCode);
        Task<string> OtpForEmailAsync(string Email);
        Task<Result<ApplicationUser>> OtpEmailConsumptionAsync(string Email, string otp);
        Task DeleteExpiredOtpsAsync();
        Task<Result<ApplicationUser>> ResendEmailOtpAsync(string Email);
    }
}
