using Ardalis.Result;
using GradeX.Domain.Entities.UserManagement;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using System.Security.Claims;

namespace GradeX.Application.Features.UserManagement.Users.EventHandlers.ChangePassword
{
    public class ChangePasswordCommand : IRequest<Result<string>>
    {

        public string? CurrentPassword { get; set; }

        public string NewPassword { get; set; } = null!;
        public string ConfirmPassword { get; set; } = null!;

    }

    public class ChangePasswordCommandHandler : IRequestHandler<ChangePasswordCommand, Result<string>>
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ILogger<ChangePasswordCommandHandler> _logger;
        private readonly ICurrentUser _currentUser;

        public ChangePasswordCommandHandler(UserManager<ApplicationUser> userManager,
                                            ILogger<ChangePasswordCommandHandler> logger,
                                            ICurrentUser currentUser)
        {
            _userManager = userManager;
            _logger = logger;
            _currentUser = currentUser;
        }

        public async Task<Result<string>> Handle(ChangePasswordCommand request, CancellationToken cancellationToken)
        {
            // ✅ 1. تحقق من مطابقة ConfirmPassword
            if (request.NewPassword != request.ConfirmPassword)
                return Result.Error("New password and confirm password do not match.");

            // ✅ 2. ابحث عن المستخدم الهدف
            var targetUser = await _userManager.FindByIdAsync(_currentUser.Id.ToString());
            if (targetUser == null)
                return Result.Error("User not found.");

            // ✅ 3. في حالة IsAdminReset تأكد إن CurrentUser هو Admin

            // ✅ 4. المستخدم يغير باسورد نفسه (عادي)
            if (string.IsNullOrWhiteSpace(request.CurrentPassword))
                return Result.Error("Current password is required.");

            var changeResult = await _userManager.ChangePasswordAsync(targetUser, request.CurrentPassword, request.NewPassword);
            if (!changeResult.Succeeded)
                return Result.Error(string.Join(" | ", changeResult.Errors.Select(e => e.Description)));

            await _userManager.UpdateSecurityStampAsync(targetUser);
            _logger.LogInformation("User {UserId} changed their password successfully.", _currentUser.Id);

            return Result.Success("PASSWORD_UPDATED_SUCCESSFULLY");
        }
    }
}
