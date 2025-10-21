

using Ardalis.Result;
using GradeX.Application.Helpers;
using GradeX.Domain.Entities.UserManagement;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;

namespace Services.SharedServices.Auth
{
    public class OTPService : IOTPService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly UserManager<ApplicationUser> _userManager;

        public OTPService(
            IUnitOfWork unitOfWork,
            UserManager<ApplicationUser> userManager
     
            )
        {
            _unitOfWork = unitOfWork;
            _userManager = userManager;
     
        }

        public string GenerateOtp()
        {
            var random = new Random();
            return random.Next(100000, 999999).ToString();
        }

        public async Task<string> OtpForEmailAsync(string phonenumber)
        {
            var otp = GenerateOtp();
            var otpEntry = new OtpEntry
            {
                phoneNumber = phonenumber,
                Code = otp
            };
            otpEntry.Created= DateTime.UtcNow;
            otpEntry.ExpiryTime = DateTime.UtcNow.AddMinutes(10);
            otpEntry.IsUsed = false;

            await _unitOfWork.Repository<OtpEntry>().AddAsync(otpEntry);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            return otp;
        }

        public async Task<Result> OtpConsumptionAsync(string phone, string otp)
        {
            var allMatching =  _unitOfWork.Repository<OtpEntry>()
                .GetAllAsNoTracking(e => e.phoneNumber == phone && !e.IsUsed && e.Code == otp);

            var otpEntry = allMatching
                .OrderByDescending(e => e.Created)
                .FirstOrDefault();

            if (otpEntry == null || otpEntry.ExpiryTime < DateTime.UtcNow)
            {
                Result.Error("Otp.InvalidOrExpired");
            }
            otpEntry.IsUsed = true;
            var user = _userManager.Users.FirstOrDefault(x=>x.PhoneNumber == phone);
            user.PhoneNumberConfirmed=true;
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();
            return Result.Success();
        }

        public async Task DeleteOtpsAsync(string phone)
        {
            var expiredOtps =  _unitOfWork.Repository<OtpEntry>()
                .GetAllAsNoTracking(e => e.phoneNumber == phone)
                .ToList();

            if (expiredOtps.Any())
            {
           
              await  _unitOfWork.Repository<OtpEntry>().DeleteRangeAsync(expiredOtps);
            }
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();
        }

        public async Task<Result> ResendOtpAsync(string phone)
        {
            var user =  _userManager.Users.FirstOrDefault(x=>x.PhoneNumber==phone);
            if (user == null)
                return Result.Error("User.NotFound");

            // Delete Otp
            await DeleteOtpsAsync(phone);

            // OTP
            var otp = await OtpForEmailAsync(phone);


            return Result.Success();

            // Send Email

            
        }
    }
}