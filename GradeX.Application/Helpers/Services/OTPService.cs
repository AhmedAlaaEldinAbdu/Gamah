using Ardalis.Result;
using GradeX.Application.Helpers.OtpHasherHelper;
using GradeX.Application.Helpers.Services;
using Microsoft.AspNetCore.Identity;
using System.Security.Cryptography;

namespace Services.SharedServices.Auth
{
    public class OTPService(IEmailService _emailService,
        IUnitOfWork _unitOfWork, UserManager<ApplicationUser> _userManager)
        : IOTPService
    {

        public string GenerateOtp()
        {
            var bytes = RandomNumberGenerator.GetBytes(4);
            var number = BitConverter.ToUInt32(bytes, 0) % 1000000;
            return number.ToString("D6");
        }

        public async Task<string> OtpForPhoneAsync(string phonenumber, string CountryCode)
        {
            //  var otp = GenerateOtp();
            var otp = "1234";

            var salt = Guid.NewGuid().ToString();
            var hashedOtp = OtpHasher.Hash(otp, salt);

            var otpEntry = new OtpEntry
            {
                CountryCode = CountryCode,
                phoneNumber = phonenumber,
                Code = hashedOtp,
                Salt = salt,
                Created = DateTime.UtcNow,
                ExpiryTime  = DateTime.UtcNow.AddSeconds(40),
                IsUsed = false
            };

            await _unitOfWork.Repository<OtpEntry>().AddAsync(otpEntry);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            return otp;
        }
        public async Task<string> OtpForEmailAsync(string Email)
        {
            var otp = "1234";

            var salt = Guid.NewGuid().ToString();
            var hashedOtp = OtpHasher.Hash(otp, salt);

            var otpEntry = new OtpEntry
            {
                Email = Email,
                Code = hashedOtp,
                Salt = salt,
                Created = DateTime.UtcNow,
                ExpiryTime = DateTime.UtcNow.AddMinutes(10),
                IsUsed = false
            };

            await _unitOfWork.Repository<OtpEntry>().AddAsync(otpEntry);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            return otp;
        }
        public async Task<Result<ApplicationUser>> OtpConsumptionAsync(string phone, string CountryCode, string otp)
        {
            var otpEntry = _unitOfWork.Repository<OtpEntry>()
                .GetAllAsTracking(e =>
                e.phoneNumber == phone &&
                e.CountryCode == CountryCode &&
                !e.IsUsed)
                .OrderByDescending(e => e.Created)
                .FirstOrDefault(); 

            if (otpEntry == null || otpEntry.ExpiryTime < DateTime.UtcNow)
            {
                return Result.Error("OTP_INVALID_OR_EXPIRED");
            }

            var hashedInput = OtpHasher.Hash(otp, otpEntry.Salt);

            if (hashedInput != otpEntry.Code)
                return Result.Error("OTP_INVALID_OR_EXPIRED");

            otpEntry.IsUsed = true;

            var user = _userManager.Users.FirstOrDefault(x
                => x.PhoneNumber == phone &&
                x.CountryCode == CountryCode);

            if (user == null)
                return Result.Error("USER_NOT_FOUND");

            user.PhoneNumberConfirmed = true;

            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            return Result.Success(user);
        }
        public async Task<Result<ApplicationUser>> OtpEmailConsumptionAsync(string Email, string otp)
        {
            var otpEntry = _unitOfWork.Repository<OtpEntry>()
                .GetAllAsTracking(e => e.Email == Email && !e.IsUsed)
                .OrderByDescending(e => e.Created)
                .FirstOrDefault(); 
                
            if (otpEntry == null || otpEntry.ExpiryTime < DateTime.UtcNow)
            {
                return Result.Error("OTP_INVALID_OR_EXPIRED");
            }

            var hashedInput = OtpHasher.Hash(otp, otpEntry.Salt);

            if (hashedInput != otpEntry.Code)
                return Result.Error("OTP_INVALID_OR_EXPIRED");

            otpEntry.IsUsed = true;

            var user = _userManager.Users.FirstOrDefault(x => x.Email == Email);

            if (user == null)
                return Result.Error("USER_NOT_FOUND");

            user.EmailConfirmed = true;

            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            return Result.Success(user);
        }
        public async Task DeleteExpiredOtpsAsync()
        {
            var expiredOtps = _unitOfWork.Repository<OtpEntry>()
                .GetAllAsTracking(e => e.ExpiryTime <= DateTime.UtcNow && !e.IsUsed)
                .ToList();

            await _unitOfWork.Repository<OtpEntry>().DeleteRangeAsync(expiredOtps);

            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();
        }
        public async Task<Result<ApplicationUser>> ResendOtpAsync(string phone, string CountryCode)
        {
            var user = _userManager.Users.FirstOrDefault(x => x.PhoneNumber == phone && x.CountryCode == CountryCode);
            if (user == null)
                return Result.Error("USER_NOT_FOUND");
            var lastOtp = await _unitOfWork.Repository<OtpEntry>().GetAllAsNoTracking(o => o.phoneNumber == phone && o.CountryCode == CountryCode)
                         .OrderByDescending(o => o.Created)
                         .FirstOrDefaultAsync();

            if (lastOtp != null)
            {
                var OtpDuration = _unitOfWork.Repository<SystemSetting>().GetAllNoTracking()
                         .FirstOrDefaultAsync().Result.OtpDuration;
                var timeSinceLastOtp = DateTime.UtcNow - lastOtp.Created;
                //if (timeSinceLastOtp.TotalMinutes < OtpDuration)
                //{
                //    var remainingSeconds = (int)((OtpDuration * 60) - timeSinceLastOtp.TotalSeconds);
                //    return Result.Error($"Otp.WaitBeforeResend ({remainingSeconds} seconds remaining)");
                //}
            }

            // OTP
            var otp = await OtpForPhoneAsync(phone, CountryCode);

            return Result.Success(user);
        }
        public async Task<Result<ApplicationUser>> ResendEmailOtpAsync(string Email)
        {
            var user = _userManager.Users.FirstOrDefault(x => x.Email == Email);

            if (user == null)
                return Result.Error("USER_NOT_FOUND");

            var otp = await OtpForEmailAsync(Email);

            var OtpDuration = _unitOfWork.Repository<SystemSetting>()
                .GetAllNoTracking()
                .FirstOrDefaultAsync().Result.OtpDuration;

            string subject = "Verification Code";
            string body = $@"
            <p>Dear {user.FullName},</p>
            <p>Your verification code is: <strong>{otp}</strong></p>
            <p>This code will expire in {OtpDuration} minutes.</p>
            <p>Thank you,<br/>Gradex Team</p>";

            await _emailService.SendEmailAsync(user.Email, subject, body);

            return Result.Success(user);
        }
    }
}