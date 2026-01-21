using Ardalis.Result;
using GradeX.Application.Helpers;
using GradeX.Domain.Entities.UserManagement;
using GradeX.Domain.Enums;
using Microsoft.AspNetCore.Identity;

namespace Services.SharedServices.Auth
{
    public class UserRegistration : IUserRegistration
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<ApplicationRole> _roleManager;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IOTPService _otpService;

        public UserRegistration(
            UserManager<ApplicationUser> userManager,
            RoleManager<ApplicationRole> roleManager,
            IOTPService otpService,
            IUnitOfWork unitOfWork)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _unitOfWork = unitOfWork;
            _otpService = otpService;
        }

        public async Task<Result<ApplicationUser>> RegisterUserAsync(UserRegisterDto dto)
        {

            // User check
            var existing = await _userManager.Users
                 .Where(u => u.Email == dto.Email || u.PhoneNumber == dto.PhoneNumber)
                 .Select(u => new { u.Id, u.Email, u.PhoneNumber })
                 .FirstOrDefaultAsync();

            if (existing != null)
            {
                if (existing.PhoneNumber == dto.PhoneNumber)
                    return Result.Error("User.AlreadyTaken");

                return Result.Error("Register.Email.AlreadyRegistered");
            }
            // Country 
            //var countryExists = await _unitOfWork.LKRepository<Country>().ExistsAsync(c => c.Id == dto.CountryId);
            //if (!countryExists)
            //    return new ReturnModelDTO { Status = false, Message = _localizer["Country.NotFound"] };

            // user
            var user = new ApplicationUser
            {
                FullName = dto.FullName,
                Email = dto.Email,
                CityId = dto.CityId,
                PhoneNumber=dto.PhoneNumber,
                LKCountryId = dto.LKCountryId,
                RegionId = dto.RegionId,
                UserName = dto.Email,
                appLanguage = dto.appLanguage,
                Longitude = dto.Longitude,
                Latitude = dto.Latitude,
                DistrictName = dto.DistrictName,
                StreetName = dto.StreetName,
                BuildingNumber = dto.BuildingNumber,
                LocationUrl = dto.LocationUrl,
                userType = dto.UserType,
                CountryCode=dto.CountryCode,



            };
         
            var createResult = await _userManager.CreateAsync(user, dto.Password);
            if (!createResult.Succeeded)
            {
                var errors = string.Join(", ", createResult.Errors.Select(e => e.Description));
                return Result.Error(errors);
            }


            // Add Role
            var roleName = ((UserType)dto.UserType).ToString();
            var roleExists = await _roleManager.RoleExistsAsync(roleName);
            if (!roleExists)
                await _roleManager.CreateAsync(new ApplicationRole { Name = roleName });
            await _userManager.AddToRoleAsync(user, roleName);

            var usercreate = await _userManager.Users
                 .Where(u => u.Email == dto.Email || u.PhoneNumber == dto.PhoneNumber)
                 .FirstOrDefaultAsync();




            return usercreate;
        }
        public async Task<Result<ApplicationUser>> ConfirmUserAsync(VerifyOtpDTO dto)
        {
            var user = await _userManager.Users.FirstOrDefaultAsync(u => u.PhoneNumber==dto.PhoneNumber&&u.CountryCode==dto.CountryCode);
            if (user == null)
                return  Result.Error( "User.NotFound");


            var otpResult = await _otpService.OtpConsumptionAsync(dto.PhoneNumber,dto.CountryCode, dto.Otp);
            if (!otpResult.IsSuccess)
                return otpResult;

            user.PhoneNumberConfirmed = true;
            await _userManager.UpdateAsync(user);

            return Result.Success(user,"ConfirmUser.Success");

        }
    }
}
