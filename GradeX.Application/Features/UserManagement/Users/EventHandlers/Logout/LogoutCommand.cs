using GradeX.Domain.Entities.UserManagement;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GradeX.Application.Features.UserManagement.Users.EventHandlers.Logout
{
    public class LogoutCommand : IRequest<Unit>
    {
    }
    public class LogoutCommandHandler : IRequestHandler<LogoutCommand, Unit>
    {
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ILogger<LogoutCommandHandler> _logger;
        private readonly ICurrentUser _currentUser;

        public LogoutCommandHandler(
            SignInManager<ApplicationUser> signInManager,
            UserManager<ApplicationUser> userManager,
            ILogger<LogoutCommandHandler> logger,
            ICurrentUser currentUser)
        {
            _signInManager = signInManager;
            _userManager = userManager;
            _logger = logger;
            _currentUser = currentUser;
        }

        public async Task<Unit> Handle(LogoutCommand request, CancellationToken cancellationToken)
        {
            try
            {
                // ✅ الحصول على المستخدم
                var user = await _userManager.FindByIdAsync(_currentUser.Id.ToString());
                if (user == null)
                    throw new Exception("User not found.");

                // ✅ تسجيل الخروج من النظام (Identity cookies)
                await _signInManager.SignOutAsync();

                // ✅ في حال تستخدم JWT refresh tokens:
                // هنا يمكنك حذف أو تعطيل الـ refresh token من قاعدة البيانات
                // await _tokenService.RevokeRefreshTokenAsync(request.Token);

                _logger.LogInformation("User {UserId} logged out successfully.", _currentUser.Id);

                return Unit.Value;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while logging out user {UserId}.", _currentUser.Id);
                throw;
            }
        }
    }

}
