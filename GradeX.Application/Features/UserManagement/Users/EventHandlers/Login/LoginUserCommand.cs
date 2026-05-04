using GradeX.Application.Features.UserManagement.Users.Commands.Dto;
using GradeX.Domain.Entities.UserManagement;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

using Microsoft.EntityFrameworkCore;
using GradeX.Infrastructure.UnitOfWorks;


namespace GradeX.Application.Features.UserManagement.Users.EventHandlers.Login
{
    public class LoginUserCommand : IRequest<LoginResultDto>
    {

        public string Email { get; set; }
        public string Password { get; set; }
    }


public class LoginCommandHandler : IRequestHandler<LoginUserCommand, LoginResultDto>
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<ApplicationRole> _roleManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IUnitOfWork _unitOfWork;
        private readonly JwtSettings _jwtSettings;

        public LoginCommandHandler(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            IOptions<JwtSettings> jwtSettings,
            RoleManager<ApplicationRole> roleManager,
            IUnitOfWork unitOfWork)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _jwtSettings = jwtSettings.Value;
            _roleManager=roleManager;
            _unitOfWork=unitOfWork;
        }

        public async Task<LoginResultDto> Handle(LoginUserCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var user = await _userManager.Users.FirstOrDefaultAsync(u => u.Email == request.Email, cancellationToken);

                if (user == null)
                    return new LoginResultDto { Success = false, Message = "The Email  is not registered." };

                var result = await _signInManager.PasswordSignInAsync(user, request.Password, false, false);

                if (!result.Succeeded)
                    return new LoginResultDto { Success = false, Message = "The password is incorrect." };

                var token = await GenerateJwtTokenAsync(user);

                return new LoginResultDto
                {
                    Success = true,
                    Message = "Login successful.",
                    Token = token,
                    SchoolBrancheId=user.SchoolBrancheId
                };
            }
            catch (Exception ex)
            {
                return new LoginResultDto { Message = ex.Message };
            }
            }
        

        private async Task<string> GenerateJwtTokenAsync(ApplicationUser user)
        {
            var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id),
            new Claim(JwtRegisteredClaimNames.Sub, user.Id),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new Claim(ClaimTypes.MobilePhone, user.PhoneNumber ?? string.Empty),
            new Claim("FullName", user.FullName ?? string.Empty),
            new Claim("SchoolBrancheId", user.SchoolBrancheId?.ToString() ?? string.Empty),
            new Claim(ClaimTypes.Email, user.Email ?? string.Empty)

        };

            var roles = await _userManager.GetRolesAsync(user);
            claims.AddRange(roles.Select(role => new Claim(ClaimTypes.Role, role)));
            var permissions = new List<string>();

            foreach (var roleName in roles)
            {
                var role = await _roleManager.FindByNameAsync(roleName);
                if (role != null)
                {
                    var rolePermissions = await _unitOfWork.Repository<RolePermission>()
                        .GetAllAsTracking()
                        .Where(rp => rp.RoleId == role.Id)
                        .Include(rp => rp.Permission)
                        .Select(rp => rp.Permission.code)
                        .ToListAsync();

                    permissions.AddRange(rolePermissions);
                }
            }

            // إزالة التكرار
            permissions = permissions.Distinct().ToList();

            // إضافتها داخل التوكن
            claims.AddRange(permissions.Select(p => new Claim("Permission", p)));
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.Key));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _jwtSettings.Issuer,
                audience: _jwtSettings.Audience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(_jwtSettings.DurationInMinutes),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }

}
