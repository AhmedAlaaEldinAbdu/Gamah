using Microsoft.AspNetCore.Http;
using GradeX.Domain.Entities.UserManagement;
using GradeX.Infrastructure.Data;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;

namespace GradeX.Infrastructure.Identity;
public class Auth0UserService
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly GradeXDbContext _dbContext;

    public Auth0UserService(IHttpContextAccessor httpContextAccessor, GradeXDbContext dbContext)
    {
        _httpContextAccessor = httpContextAccessor;
        _dbContext = dbContext;
    }

    public async Task<ApplicationUser> GetCurrentUserAsync()
    {
        var userId = _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userId)) return null;

        return await _dbContext.Users
            .Include(u => u.UserRoles)
            .ThenInclude(ur => ur.Role)
            .ThenInclude(r => r.RolePermissions)
            .ThenInclude(rp => rp.Permission)
            .FirstOrDefaultAsync(u => u.Auth0Id == userId); // Use Auth0 ID as a unique identifier
    }
}