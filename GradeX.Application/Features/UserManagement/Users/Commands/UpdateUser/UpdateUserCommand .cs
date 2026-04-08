using Ardalis.Result;
using GradeX.Application.Common.Exceptions;
using GradeX.Application.Features.UserManagement.Users.Commands.Dto;
using GradeX.Domain.Entities.UserManagement;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace GradeX.Application.Features.UserManagement.Users.Commands.UpdateUser
{
    public class UpdateUserCommand : IRequest<Result<ApplicationUserDto>>
    {
        public string UserId { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string RoleId { get; set; }
        public string PhoneNumber { get; set; }
        public Guid LKCountryId { get; set; }
        public string CountryCode { get; set; }
        public Guid? SchoolBrancheId { get; set; }


    }

    public class UpdateUserCommandHandler : IRequestHandler<UpdateUserCommand, Result<ApplicationUserDto>>
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<ApplicationRole> _roleManager;
        private readonly IGradeXDbContext _context;

        public UpdateUserCommandHandler(
            UserManager<ApplicationUser> userManager,
            RoleManager<ApplicationRole> roleManager,
            IGradeXDbContext context)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _context = context;
        }

        public async Task<Result<ApplicationUserDto>> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
        {
            // ✅ التحقق أن المستخدم موجود
            var user = await _userManager.FindByIdAsync(request.UserId);
          

            // ✅ تحديث بيانات المستخدم
            user.FullName = request.FullName;
            user.Email = request.Email;
            user.UserName = request.Email;
            user.PhoneNumber = request.PhoneNumber;
            user.LKCountryId = request.LKCountryId;
            user.CountryCode = request.CountryCode;
            user.SchoolBrancheId=request.SchoolBrancheId;

            var updateResult = await _userManager.UpdateAsync(user);
            if (!updateResult.Succeeded)
                return Result.Error($"FAILED_TO_UPDATE_USER: {string.Join(", ", updateResult.Errors.Select(e => e.Description))}");

            // ✅ التحقق من وجود الدور الجديد
            var newRole = await _roleManager.FindByIdAsync(request.RoleId);
            if (newRole == null)
                return Result.Error("ROLE_NOT_FOUND");

            // ✅ إزالة الأدوار القديمة
            var currentRoles = await _userManager.GetRolesAsync(user);
            if (currentRoles.Any())
            {
                var removeResult = await _userManager.RemoveFromRolesAsync(user, currentRoles);
                if (!removeResult.Succeeded)
                    return Result.Error($"FAILED_TO_REMOVE_OLD_ROLES: {string.Join(", ", removeResult.Errors.Select(e => e.Description))}");
            }

            // ✅ إضافة الدور الجديد
            var addResult = await _userManager.AddToRoleAsync(user, newRole.Name);
            if (!addResult.Succeeded)
                return Result.Error($"FAILED_TO_ASSIGN_NEW_ROLE: {string.Join(", ", addResult.Errors.Select(e => e.Description))}");

            // ✅ تجهيز البيانات للإرجاع
            var response = new ApplicationUserDto
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                Roles = new List<string> { newRole.Name }
            };

            return Result.Success(response, "USER_UPDATED_SUCCESSFULLY");
        }
    }
}
