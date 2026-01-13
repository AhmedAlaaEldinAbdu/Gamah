using Ardalis.Result;
using GradeX.Application.Helpers;
using GradeX.Application.Helpers.Dto;
using GradeX.Application.Helpers.Interface;
using GradeX.Domain.Entities.UserManagement;
using Microsoft.AspNetCore.Identity;

namespace Services.SharedServices.Auth
{
    public class PasswordService(ITokenService _tokenService,
        UserManager<ApplicationUser> _userManager,
        IOTPService _otpService)
        : IPasswordService
    {
        public async Task<Result<ApplicationUser>> ChangePasswordAsync(ChangePasswordDTO dto, string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return Result.Error("User.NotFound");


            var result = await _userManager.ChangePasswordAsync(user, dto.OldPassword, dto.NewPassword);
            if (!result.Succeeded)
            {
                var errors = string.Join("; ", result.Errors.Select(e => e.Description));
                return Result.Error(errors);
            }

            return Result.Success(user);
        }
        //public async SchoolTask<ReturnModelDTO> ConfirmResetPasswordAsync(VerifyOtpDTO dto)

        //{
        // var opt=  await  _otpService.OtpConsumptionAsync(dto.PhoneNumber, dto.Otp);
        //    if(!opt.IsSuccess)
        //    {

        //    }

        //    var otpCheckResult = await _otpService.OtpConsumptionAsync(dto.Email, dto.Otp);

        //    if (!otpCheckResult.Status)
        //        return otpCheckResult;
        //    return new ReturnModelDTO { Status = true, Message = _localizer["ResetPassword.VerificationSuccess"] };
        //}

        public async Task<Result<ApplicationUser>> ResetPasswordAsync(ResetPasswordRequestDTO dto)
        {
            // تحقق من الـ OTP
            var opt = await _otpService.OtpConsumptionAsync(dto.PhoneNumber, dto.CountryCode, dto.Otp);
            if (!opt.IsSuccess)
                return Result.Error("Otp.InvalidOrExpired");

            // جلب المستخدم
            var user = await _userManager.Users.FirstOrDefaultAsync(x => x.PhoneNumber == dto.PhoneNumber && x.CountryCode == dto.CountryCode);
            if (user == null)
                return Result.Error("User.NotFound");

            var hasPassword = await _userManager.HasPasswordAsync(user);

            IdentityResult result;

            if (hasPassword)
            {
                // في حالة وجود باسورد حالي، استخدم ChangePasswordAsync
                // بس بما إننا معندناش الباسورد القديم، نقدر نستخدم ResetPasswordToken
                var resetToken = await _userManager.GeneratePasswordResetTokenAsync(user);
                result = await _userManager.ResetPasswordAsync(user, resetToken, dto.Password);
            }
            else
            {
                // لو المستخدم ملوش باسورد أساسًا
                result = await _userManager.AddPasswordAsync(user, dto.Password);

            }

            if (!result.Succeeded)
            {
                var errors = string.Join("; ", result.Errors.Select(e => e.Description));
                return Result.Error(errors);
            }

            return Result.Success(user);
        }
        public async Task<Result<ApplicationUser>> ResetPasswordTeacherAsync(ResetPasswordTeacherDto dto, string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return Result.Error("User.NotFound");

            var hasPassword = await _userManager.HasPasswordAsync(user);

            IdentityResult result;

            if (hasPassword)
            {
                // في حالة وجود باسورد حالي، استخدم ChangePasswordAsync
                // بس بما إننا معندناش الباسورد القديم، نقدر نستخدم ResetPasswordToken
                var resetToken = await _userManager.GeneratePasswordResetTokenAsync(user);
                result = await _userManager.ResetPasswordAsync(user, resetToken, dto.Password);
            }
            else
            {
                // لو المستخدم ملوش باسورد أساسًا
                result = await _userManager.AddPasswordAsync(user, dto.Password);
            }

            if (!result.Succeeded)
            {
                var errors = string.Join("; ", result.Errors.Select(e => e.Description));
                return Result.Error(errors);
            }

            return Result.Success(user);
        }

        public async Task<Result<ApplicationUser>> ResetEmailPasswordAsync(ResetEmailPasswordRequestDTO dto)
        {
            // تحقق من الـ OTP
            var opt = await _otpService.OtpEmailConsumptionAsync(dto.Email, dto.Otp);
            if (!opt.IsSuccess)
                return Result.Error("Otp.InvalidOrExpired");

            // جلب المستخدم
            var user = await _userManager.Users.FirstOrDefaultAsync(x => x.Email == dto.Email);
            if (user == null)
                return Result.Error("User.NotFound");

            var hasPassword = await _userManager.HasPasswordAsync(user);

            IdentityResult result;

            if (hasPassword)
            {
                // في حالة وجود باسورد حالي، استخدم ChangePasswordAsync
                // بس بما إننا معندناش الباسورد القديم، نقدر نستخدم ResetPasswordToken
                var resetToken = await _userManager.GeneratePasswordResetTokenAsync(user);
                result = await _userManager.ResetPasswordAsync(user, resetToken, dto.Password);
            }
            else
            {
                // لو المستخدم ملوش باسورد أساسًا
                result = await _userManager.AddPasswordAsync(user, dto.Password);
            }

            if (!result.Succeeded)
            {
                var errors = string.Join("; ", result.Errors.Select(e => e.Description));
                return Result.Error(errors);
            }

            return Result.Success(user);
        }
        public async Task<Result<VerifyForgetPasswordResponseDto>> VerifyForgetPassword(VerifyForgetPasswordDto dto)
        {

            Result<ApplicationUser> otpResult;

            if (!string.IsNullOrWhiteSpace(dto.Email))
            {
                otpResult = await _otpService.OtpEmailConsumptionAsync(
                    dto.Email, dto.Otp);
            }
            else
            {
                otpResult = await _otpService.OtpConsumptionAsync
                    (dto.PhoneNumber, dto.CountryCode, dto.Otp);
            }

            if (!otpResult.IsSuccess)
                return Result.Unauthorized("INVALID_OTP");

            var user = otpResult.Value;

            var resetToken = await _userManager.GeneratePasswordResetTokenAsync(user);


            return Result.Success(new VerifyForgetPasswordResponseDto
            {
                ResetToken = resetToken,
                UserId=user.Id
            });
        }
    }
}
