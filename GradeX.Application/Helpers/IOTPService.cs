using Ardalis.Result;
using GradeX.Domain.Entities.UserManagement;
using Microsoft.AspNetCore.Identity;

namespace GradeX.Application.Helpers
{
    public interface IOTPService
    {
        Task<string> OtpForPhoneAsync(string phonenumber);
        Task<Result> OtpConsumptionAsync(string phone, string otp);
        Task DeleteOtpsAsync(string phone);
        Task<Result> ResendOtpAsync(string phone);
        Task<string> OtpForEmailAsync(string Email);
        Task<Result> OtpEmailConsumptionAsync(string Email, string otp);
        Task DeleteEmailOtpsAsync(string Email);
        Task<Result> ResendEmailOtpAsync(string Email);
      











    }
}
