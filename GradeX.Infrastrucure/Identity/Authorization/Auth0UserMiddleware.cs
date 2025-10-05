using GradeX.Infrastructure.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Rega.Rega.GradeX.Application.Common.Interfaces;
using System.IdentityModel.Tokens.Jwt;


namespace GradeX.Infrastructure.Identity.Authorization;



public class Auth0UserMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<Auth0UserMiddleware> _logger;

    public Auth0UserMiddleware(RequestDelegate next, ILogger<Auth0UserMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context, GradeXDbContext dbContext, ICurrentUser currentUser)
    {
        var authHeader = context.Request.Headers["Authorization"].FirstOrDefault();
        if (authHeader == null || !authHeader.StartsWith("Bearer "))
         {
            await _next(context);
            return;
        }

        var token = authHeader.Substring("Bearer ".Length).Trim();
        var handler = new JwtSecurityTokenHandler();

        if (!handler.CanReadToken(token))
        {
            await _next(context);
            return;
        }

        try
        {
            var jwtToken = handler.ReadJwtToken(token);
            var (auth0Id, email) = ExtractClaims(jwtToken);

            if (string.IsNullOrEmpty(auth0Id) || string.IsNullOrEmpty(email))
            {
                await _next(context);
                return;
            }

            await FindAndFillUserAsync(dbContext, auth0Id, email , currentUser);


            _logger.LogInformation("Current user set: {UserId}, {UserName}", currentUser.Id, currentUser.UserName);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while processing the JWT token.");
            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
            return;
        }

        await _next(context);
    }

    private (string auth0Id, string email) ExtractClaims(JwtSecurityToken jwtToken)
    {
        var auth0Id = jwtToken.Claims.FirstOrDefault(c => c.Type == "sub")?.Value;
        var email = jwtToken.Claims.FirstOrDefault(c => c.Type == "email")?.Value;
        return (auth0Id, email);
    }

    private async Task FindAndFillUserAsync(GradeXDbContext dbContext, string auth0Id, string email, ICurrentUser currentUser)
    {
        var user = await dbContext.Users
            .Include(u => u.UserRoles)
            .ThenInclude(u => u.Role)
            .FirstOrDefaultAsync(u => u.Email == email);

        if (user == null)
            throw new UnauthorizedAccessException("This User cannot access the system. Please contact the system admin.");

        // Get user permissions separately
        var permissions = await dbContext.RolePermissions
            .Where(rp => user.UserRoles.Select(ur => ur.RoleId).Contains(rp.RoleId))
            .Include(rp => rp.Permission)
            .Select(rp => rp.Permission.Name)
            .Distinct()
            .ToListAsync();

        var roles = user.UserRoles
            .Select(a=>a.Role.Name)
            .Distinct()
            .ToList();


        if (user.Auth0Id == null)
        {
            user.Auth0Id = auth0Id;
            dbContext.Users.Update(user);
            await dbContext.SaveChangesAsync();
        }

        // Populate the CurrentUser object
        currentUser.Id = Guid.Parse(user.Id);
        currentUser.Auth0Id = user.Auth0Id;
        currentUser.UserName = user.UserName;
        currentUser.PermissionsList = permissions;
        currentUser.Roles = roles;
    }

}