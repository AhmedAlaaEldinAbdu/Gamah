using Ardalis.Result;
using GradeX.Domain.Entities.UserManagement;
using Microsoft.AspNetCore.Identity;

namespace GradeX.Application.Helpers
{
    public interface IOTPService
    {
        Task<string> OtpForPhoneAsync(string phonenumber ,string CountryCode);
        Task<Result<ApplicationUser>> OtpConsumptionAsync(string phone, string CountryCode, string otp);
        Task DeleteOtpsAsync(string phone, string CountryCode);
        Task<Result<ApplicationUser>> ResendOtpAsync(string phone, string CountryCode);
        Task<string> OtpForEmailAsync(string Email);
        Task<Result<ApplicationUser>> OtpEmailConsumptionAsync(string Email, string otp);
        Task DeleteEmailOtpsAsync(string Email);
        Task<Result<ApplicationUser>> ResendEmailOtpAsync(string Email);
      











    }
}
