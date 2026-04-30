using MediatR;
using Microsoft.AspNetCore.Identity;
using GradeX.Domain.Entities.UserManagement;
using GradeX.Application.Features.UserManagement.Users.Commands.Dto;

namespace GradeX.Application.Features.UserManagement.Users.Commands.CreateSchoolOwner
{
    public class CreateSchoolOwnerHandler : IRequestHandler<CreateSchoolOwnerCommand, ResponseResult<SchoolOwnerDto>>
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public CreateSchoolOwnerHandler(
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }

        public async Task<ResponseResult<SchoolOwnerDto>> Handle(
            CreateSchoolOwnerCommand request,
            CancellationToken cancellationToken)
        {
            


            // 3. Create user entity
            var user = new ApplicationUser
            {
                UserName = request.Email,
                Email = request.Email,
                FullName = request.FullName,
                PhoneNumber = request.CountryCode + request.PhoneNumber,
                LKCountryId = request.LKCountryId
            };

            // 4. Create user in Identity
            var createResult = await _userManager.CreateAsync(user, request.Password);

            if (!createResult.Succeeded)
            {
                return ResponseResult<SchoolOwnerDto>.Error(
                    string.Join(", ", createResult.Errors.Select(e => e.Description))
                );
            }

            // 5. Ensure Role exists
            var roleName = "SchoolOwner";

            var roleExists = await _roleManager.RoleExistsAsync(roleName);
            if (!roleExists)
            {
                var roleResult = await _roleManager.CreateAsync(new IdentityRole(roleName));

                if (!roleResult.Succeeded)
                {
                    return ResponseResult<SchoolOwnerDto>.Error(
                        string.Join(", ", roleResult.Errors.Select(e => e.Description))
                    );
                }
            }

            // 6. Assign user to role
            var addToRoleResult = await _userManager.AddToRoleAsync(user, roleName);

            if (!addToRoleResult.Succeeded)
            {
                return ResponseResult<SchoolOwnerDto>.Error(
                    string.Join(", ", addToRoleResult.Errors.Select(e => e.Description))
                );
            }
            var schoolOwner = new SchoolOwnerDto
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                LKCountryId = user.LKCountryId,
                CountryCode=user.CountryCode,
            };

            // 7. Success
            return ResponseResult<SchoolOwnerDto>.Success(schoolOwner);
        }
    }
}