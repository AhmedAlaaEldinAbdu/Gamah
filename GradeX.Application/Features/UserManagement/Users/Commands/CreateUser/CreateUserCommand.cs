using Ardalis.Result;
using GradeX.Application.Common.Constants;
using GradeX.Application.Common.Exceptions;
using GradeX.Application.Features.UserManagement.Users.Commands.Dto;
using GradeX.Domain.Entities.UserManagement;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace GradeX.Application.Features.UserManagement.Users.Commands.CreateUser
{
    public class CreateUserCommand : IRequest<Result<ApplicationUserDto>>
    {
        public string FullName { get; set; }
        public string Email { get; set; }
        public string RoleId { get; set; }
        public string PhoneNumber { get; set; }
        public Guid LKCountryId { get; set; }
        public string CountryCode { get; set; }
        public Guid? SchoolBrancheId { get; set; }



    }

    public class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, Result<ApplicationUserDto>>
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<ApplicationRole> _roleManager;

        public CreateUserCommandHandler(UserManager<ApplicationUser> userManager, RoleManager<ApplicationRole> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }

        public async Task<Result<ApplicationUserDto>> Handle(CreateUserCommand request, CancellationToken cancellationToken)
        {
            // ✅ تحقق من وجود الدور
            var role = await _roleManager.FindByIdAsync(request.RoleId);
            if (role == null)
                return Result.Error("ROLE_NOT_FOUND");

            // ✅ تحقق من وجود المستخدم مسبقًا
            var existingUser = await _userManager.FindByEmailAsync(request.Email);
            if (existingUser != null)
                return Result.Error("USER_ALREADY_EXISTS");

            // ✅ إنشاء المستخدم الجديد
            var user = new ApplicationUser
            {
                UserName = request.Email,
                Email = request.Email,
                FullName = request.FullName,
                PhoneNumber = request.PhoneNumber,
                LKCountryId=request.LKCountryId,
                EmailConfirmed = true,
                PhoneNumberConfirmed = true,
                CountryCode=request.CountryCode,
                SchoolBrancheId=request.SchoolBrancheId,
                
                
                
                
            };

            var userResult = await _userManager.CreateAsync(user, AppConstant.DefaultPassword);

            if (!userResult.Succeeded)
                return Result.Error($"FAILED_TO_CREATE_USER: {string.Join(", ", userResult.Errors.Select(e => e.Description))}");

            // ✅ إضافة المستخدم إلى الدور
            var roleResult = await _userManager.AddToRoleAsync(user, role.Name);
            if (!roleResult.Succeeded)
                return Result.Error($"FAILED_TO_ADD_ROLE: {string.Join(", ", roleResult.Errors.Select(e => e.Description))}");

            // ✅ إنشاء DTO للنتيجة
            var response = new ApplicationUserDto
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                LKCountryId=user.LKCountryId,
                Roles = new List<string> { role.Name }
            };

            return Result.Success(response, "USER_CREATED_SUCCESSFULLY");
        }
    }
}
