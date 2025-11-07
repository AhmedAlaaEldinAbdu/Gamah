

using Ardalis.Result;
using GradeX.Application.Helpers;
using GradeX.Application.Helpers.Services;
using GradeX.Domain.Entities;
using GradeX.Domain.Entities.UserManagement;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Services.SharedServices.Auth
{
    public class OTPService : IOTPService
    {
        private readonly IEmailService _emailService;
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

        public async Task<string> OtpForPhoneAsync(string phonenumber , string CountryCode)
        {
            //  var otp = GenerateOtp();
            var otp = "1234";
            var otpEntry = new OtpEntry
            {
                CountryCode= CountryCode,
                phoneNumber = phonenumber,
                Code = otp
            };
            otpEntry.Created= DateTime.UtcNow;
            otpEntry.ExpiryTime = DateTime.UtcNow.AddSeconds(10);
            otpEntry.IsUsed = false;

            await _unitOfWork.Repository<OtpEntry>().AddAsync(otpEntry);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            return otp;
        }
        public async Task<string> OtpForEmailAsync(string Email)
        {
            var otp = GenerateOtp();
            var otpEntry = new OtpEntry
            {
                Email = Email,
                Code = otp
            };
            otpEntry.Created = DateTime.UtcNow;
            otpEntry.ExpiryTime = DateTime.UtcNow.AddMinutes(10);
            otpEntry.IsUsed = false;

            await _unitOfWork.Repository<OtpEntry>().AddAsync(otpEntry);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            return otp;
        }

        public async Task<Result<ApplicationUser>> OtpConsumptionAsync(string phone, string CountryCode, string otp)
        {
            var allMatching =  _unitOfWork.Repository<OtpEntry>()
                .GetAllAsNoTracking(e => e.phoneNumber == phone &&e.CountryCode==CountryCode&& !e.IsUsed && e.Code == otp);

            var otpEntry = allMatching
                .OrderByDescending(e => e.Created)
                .FirstOrDefault();

            if (otpEntry == null || otpEntry.ExpiryTime > DateTime.UtcNow)
            {
                return Result.Error("Otp.InvalidOrExpired");
            }
            otpEntry.IsUsed = true;
            var user = _userManager.Users.FirstOrDefault(x=>x.PhoneNumber == phone&&x.CountryCode ==CountryCode);
            user.PhoneNumberConfirmed=true;
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();
            return Result.Success(user);
        }
        public async Task<Result> OtpEmailConsumptionAsync(string Email, string otp)
        {
            var allMatching = _unitOfWork.Repository<OtpEntry>()
                .GetAllAsNoTracking(e => e.Email == Email && !e.IsUsed && e.Code == otp);

            var otpEntry = allMatching
                .OrderByDescending(e => e.Created)
                .FirstOrDefault();

            if (otpEntry == null || otpEntry.ExpiryTime < DateTime.UtcNow)
            {
                return Result.Error("Otp.InvalidOrExpired");
            }
            otpEntry.IsUsed = true;
            var user = _userManager.Users.FirstOrDefault(x => x.Email == Email);
            user.EmailConfirmed = true;
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();
            return Result.Success();
        }

        public async Task DeleteOtpsAsync(string phone , string CountryCode)
        {
            var expiredOtps =  _unitOfWork.Repository<OtpEntry>()
                .GetAllAsNoTracking(e => e.phoneNumber == phone && e.CountryCode == CountryCode)
                .ToList();

            if (expiredOtps.Any())
            {
           
              await  _unitOfWork.Repository<OtpEntry>().DeleteRangeAsync(expiredOtps);
            }
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();
        }

        public async Task DeleteEmailOtpsAsync(string Email)
        {
            var expiredOtps = _unitOfWork.Repository<OtpEntry>()
                .GetAllAsNoTracking(e => e.Email == Email)
                .ToList();

            if (expiredOtps.Any())
            {

                await _unitOfWork.Repository<OtpEntry>().DeleteRangeAsync(expiredOtps);
            }
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();
        }

        public async Task<Result<ApplicationUser>> ResendOtpAsync(string phone,string CountryCode)
        {
            var user =  _userManager.Users.FirstOrDefault(x=>x.PhoneNumber == phone &&x.CountryCode==CountryCode);
            if (user == null)
                return Result.Error("User.NotFound");
            var lastOtp = await _unitOfWork.Repository<OtpEntry>().GetAllAsNoTracking(o => o.phoneNumber == phone&&o.CountryCode==CountryCode)
                         .OrderByDescending(o => o.Created)
                         .FirstOrDefaultAsync();

            if (lastOtp != null)
            {
                var OtpDuration =  _unitOfWork.Repository<SystemSetting>().GetAllNoTracking()
                         .FirstOrDefaultAsync().Result.OtpDuration;
                var timeSinceLastOtp = DateTime.UtcNow - lastOtp.Created;
                //if (timeSinceLastOtp.TotalMinutes < OtpDuration)
                //{
                //    var remainingSeconds = (int)((OtpDuration * 60) - timeSinceLastOtp.TotalSeconds);
                //    return Result.Error($"Otp.WaitBeforeResend ({remainingSeconds} seconds remaining)");
                //}
            }

            // Delete Otp
            await DeleteOtpsAsync(phone ,CountryCode );

            // OTP
            var otp = await OtpForPhoneAsync(phone, CountryCode);


            return Result.Success(user);

            // Send Email

            
        }
        public async Task<Result> ResendEmailOtpAsync(string Email)
        {
            var user = _userManager.Users.FirstOrDefault(x => x.Email == Email);
            if (user == null)
                return Result.Error("User.NotFound");
            var lastOtp = await _unitOfWork.Repository<OtpEntry>().GetAllAsNoTracking(o => o.Email == Email)
                         .OrderByDescending(o => o.Created)
                         .FirstOrDefaultAsync();
            var OtpDuration = 0;
            if (lastOtp != null)
            {
                 OtpDuration = _unitOfWork.Repository<SystemSetting>().GetAllNoTracking()
                         .FirstOrDefaultAsync().Result.OtpDuration;
                var timeSinceLastOtp = DateTime.UtcNow - lastOtp.Created;
                if (timeSinceLastOtp.TotalMinutes < OtpDuration)
                {
                    var remainingSeconds = (int)((OtpDuration * 60) - timeSinceLastOtp.TotalSeconds);
                    return Result.Error($"Otp.WaitBeforeResend ({remainingSeconds} seconds remaining)");
                }
            }

            // Delete Otp
            await DeleteEmailOtpsAsync(Email);

            // OTP
            var otp = await OtpForEmailAsync(Email);
            string subject = " Verification Code";
            string body = $@"
                    <p>Dear {user.FullName},</p>
                    <p>Your verification code is: <strong>{otp}</strong></p>
                    <p>This code will expire in {OtpDuration} minutes.</p>
                    <p>Thank you,<br/>Load24 Team</p>";

            await _emailService.SendEmailAsync(user.Email, subject, body);


            return Result.Success();

            // Send Email


        }

    }
}