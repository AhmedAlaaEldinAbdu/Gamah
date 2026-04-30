using GradeX.Application.Features.UserManagement.Users.Commands.Dto;
using GradeX.Application.Helpers.Dto;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Services.SharedServices.Auth;

namespace GradeX.Application.Features.UserManagement.Users.EventHandlers.Login
{
    public class LoginLandingCommand : IRequest<ResponseResult<LoginLandingDto>>
    {
        public Role Role { get; set; }
        public string CountryCode { get; set; }
        public string PhoneNumber { get; set; }
        public string Password { get; set; }
    }
    public class LoginLandingCommandHandler
        : IRequestHandler<LoginLandingCommand, ResponseResult<LoginLandingDto>>
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<ApplicationRole> _roleManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IUnitOfWork _unitOfWork;
        private readonly JwtSettings _jwtSettings;
        private readonly ILoginService _loginService;

        public LoginLandingCommandHandler(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            IOptions<JwtSettings> jwtSettings,
            RoleManager<ApplicationRole> roleManager,
            IUnitOfWork unitOfWork,
            ILoginService loginService)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _jwtSettings = jwtSettings.Value;
            _roleManager = roleManager;
            _unitOfWork = unitOfWork;
            _loginService = loginService;
        }

        public async Task<ResponseResult<LoginLandingDto>> Handle(
            LoginLandingCommand request,
            CancellationToken cancellationToken)
        {
            var result = await _loginService.LoginAsync(new LoginRequestDTO
            {
                PhoneNumber = request.PhoneNumber,
                Password = request.Password,
                CountryCode = request.CountryCode,
                Role= request.Role,
            });

            if (!result.IsSuccess)
            {
                var errors = string.Join(", ", result.Errors);
                return ResponseResult<LoginLandingDto>.Error(errors);
            }

            return ResponseResult<LoginLandingDto>.Success(new LoginLandingDto { Token = result.Value.Token }, "Login successfully");
        }
    }
}