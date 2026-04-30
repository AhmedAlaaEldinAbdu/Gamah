using Ardalis.Result;
using GradeX.Application.Features.Teachers.Dto;
using GradeX.Application.Helpers.Dto;
using Microsoft.AspNetCore.Identity;

namespace Services.SharedServices.Auth
{
    public class LoginService : ILoginService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ITokenService _tokenService;

        public LoginService(
            UserManager<ApplicationUser> userManager,
            ITokenService tokenService

            )
        {
            _userManager = userManager;
            _tokenService = tokenService;
        }

        public async Task<Result<LoginResponsDto>> LoginAsync(LoginRequestDTO dto)
        {
            var user = await _userManager.Users
                .FirstOrDefaultAsync(u => u.PhoneNumber == dto.PhoneNumber &&
                u.CountryCode == dto.CountryCode);

            if (user == null)
                return Result.Error("PHONE_NUMBER_NOT_REGISTER");

            if (dto.UserType != null && !await _userManager.IsInRoleAsync(user, dto.UserType.Value.ToString()))
                return Result.Error("ROLE_NOT_MATCHED");


            var valid = await _userManager.CheckPasswordAsync(user, dto.Password);
            if (!valid)
                return Result.Error("PASSWORD_INCORRECT");

            //if (!user.PhoneNumberConfirmed)
            //{
            //    await _otpService.ResendOtpAsync(user.PhoneNumber,user.CountryCode);

            //    return Result.Error("OTP_SENT");


            //}

            var response = new LoginResponsDto
            {
                Token = await _tokenService.GenerateJwtTokenAsync(user),
                UserId = user.Id,
                PhoneNumberConfirmed = user.PhoneNumberConfirmed,
            };
            return Result.Success(response, "LOGGED_IN_SECCUSSEFULY");
        }
    }
}
