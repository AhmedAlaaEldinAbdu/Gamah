using Ardalis.Result;
using GradeX.Application.Helpers;
using GradeX.Application.Helpers.Dto;
using GradeX.Application.Helpers.Interface;
using GradeX.Domain.Entities.UserManagement;
using Microsoft.AspNetCore.Identity;

namespace Services.SharedServices.Auth
{
    public class LoginService : ILoginService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IOTPService _otpService;
        private readonly ITokenService _tokenService;

        public LoginService(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            ITokenService tokenService,
            IOTPService otpService,
            IUnitOfWork unitOfWork
            )
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _tokenService = tokenService;
            _otpService = otpService;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<string>> LoginAsync(LoginRequestDTO dto)
        {
            var user = await _userManager.Users.AsNoTracking()
                .FirstOrDefaultAsync(u => u.PhoneNumber == dto.PhoneNumber &&
                u.CountryCode == dto.CountryCode);

            if (user == null)
                return Result.Error("PHONE_NUMBER_NOT_REGISTER");

            var result = await _signInManager.PasswordSignInAsync(user, dto.Password, false, false);

            if (!result.Succeeded)
                return Result.Error("PASSWORD_INCORRECT");
            //if (!user.PhoneNumberConfirmed)
            //{
            //    await _otpService.ResendOtpAsync(user.PhoneNumber,user.CountryCode);

            //    return Result.Error("OTP_SENT");


            //}

            var token = await _tokenService.GenerateJwtTokenAsync(user);

            return Result.Success(token, "LOGED_IN_SECCUSSEFUL");
        }
    }
}
