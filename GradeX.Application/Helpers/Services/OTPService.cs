using Ardalis.Result;
using GradeX.Application.Helpers.Services;
using Microsoft.AspNetCore.Identity;

namespace Services.SharedServices.Auth
{
    public class OTPService(IEmailService _emailService,
        IUnitOfWork _unitOfWork, UserManager<ApplicationUser> _userManager)
        : IOTPService
    {

        public string GenerateOtp()
        {
            var random = new Random();
            return random.Next(100000, 999999).ToString();
        }

        public async Task<string> OtpForPhoneAsync(string phonenumber, string CountryCode)
        {
            //  var otp = GenerateOtp();
            var otp = "1234";
            var otpEntry = new OtpEntry
            {
                CountryCode = CountryCode,
                phoneNumber = phonenumber,
                Code = otp
            };
            otpEntry.Created = DateTime.UtcNow;
            otpEntry.ExpiryTime = DateTime.UtcNow.AddSeconds(40);
            otpEntry.IsUsed = false;

            await _unitOfWork.Repository<OtpEntry>().AddAsync(otpEntry);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            return otp;
        }
        public async Task<string> OtpForEmailAsync(string Email)
        {
            var otp = "1234";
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
            var allMatching = _unitOfWork.Repository<OtpEntry>()
                .GetAllAsNoTracking(e => e.phoneNumber == phone && e.CountryCode == CountryCode && !e.IsUsed && e.Code == otp);

            var otpEntry = allMatching
                .OrderByDescending(e => e.Created)
                .FirstOrDefault();

            if (otpEntry == null || otpEntry.ExpiryTime < DateTime.UtcNow)
            {
                return Result.Error("OTP_INVALID_OR_EXPIRED");
            }
            otpEntry.IsUsed = true;
            var user = _userManager.Users.FirstOrDefault(x => x.PhoneNumber == phone && x.CountryCode == CountryCode);
            user.PhoneNumberConfirmed = true;
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();
            return Result.Success(user);
        }
        public async Task<Result<ApplicationUser>> OtpEmailConsumptionAsync(string Email, string otp)
        {
            var allMatching = _unitOfWork.Repository<OtpEntry>()
                .GetAllAsNoTracking(e => e.Email == Email && !e.IsUsed && e.Code == otp);

            var otpEntry = allMatching
                .OrderByDescending(e => e.Created)
                .FirstOrDefault();

            if (otpEntry == null || otpEntry.ExpiryTime < DateTime.UtcNow)
            {
                return Result.Error("OTP_INVALID_OR_EXPIRED");
            }
            otpEntry.IsUsed = true;
            var user = _userManager.Users.FirstOrDefault(x => x.Email == Email);
            user.EmailConfirmed = true;
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();
            return Result.Success(user);
        }
        public async Task DeleteOtpsAsync(string phone, string CountryCode)
        {
            var expiredOtps = _unitOfWork.Repository<OtpEntry>()
                .GetAllAsNoTracking(e => e.phoneNumber == phone && e.CountryCode == CountryCode)
                .ToList();

            if (expiredOtps.Any())
            {

                await _unitOfWork.Repository<OtpEntry>().DeleteRangeAsync(expiredOtps);
            }
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();
        }

        public async Task DeleteExpiredOtpsAsync()
        {
            var expiredOtps = _unitOfWork.Repository<OtpEntry>()
                .GetAllAsTracking(e => e.ExpiryTime <= DateTime.UtcNow)
                .ToList();

            await _unitOfWork.Repository<OtpEntry>().DeleteRangeAsync(expiredOtps);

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

            var otp = "1234";
            await OtpForEmailAsync(Email);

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