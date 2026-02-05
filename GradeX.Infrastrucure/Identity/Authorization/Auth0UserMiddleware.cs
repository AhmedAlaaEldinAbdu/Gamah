using GradeX.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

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

    public async Task InvokeAsync(
        HttpContext context,
        GradeXDbContext dbContext,
        ICurrentUser currentUser)
    {
        var endpoint = context.GetEndpoint();
        if (endpoint?.Metadata?.GetMetadata<AllowAnonymousAttribute>() != null)
        {
            await _next(context);
            return;
        }
        if (context.Request.Path.StartsWithSegments("/Uploads"))
        {
            await _next(context);
            return;
        }

        var authHeader = context.Request.Headers["Authorization"].FirstOrDefault();

        //Missing Authorization Header
        if (string.IsNullOrWhiteSpace(authHeader))
        {
            await WriteUnauthorizedAsync(context,
                "Authorization header is missing.");
            return;
        }

        //Invalid Authorization Scheme
        if (!authHeader.StartsWith("Bearer "))
        {
            await WriteUnauthorizedAsync(context,
                "Invalid authorization scheme. Bearer token is required.");
            return;
        }

        var token = authHeader.Replace("Bearer ", "").Trim();
        var handler = new JwtSecurityTokenHandler();

        //Invalid Token Format
        if (!handler.CanReadToken(token))
        {
            await WriteUnauthorizedAsync(context,
                "Invalid or malformed access token.");
            return;
        }

        try
        {
            var jwtToken = handler.ReadJwtToken(token);

            var identity = new ClaimsIdentity(jwtToken.Claims, "jwt");
            context.User = new ClaimsPrincipal(identity);

            var (auth0Id, email) = ExtractClaims(jwtToken);

            //Missing Required Claims
            if (string.IsNullOrEmpty(auth0Id) || string.IsNullOrEmpty(email))
            {
                await WriteUnauthorizedAsync(context,
                    "Required user claims are missing in the token.");
                return;
            }

            // Load User & Permissions
            await FindAndFillUserAsync(dbContext, auth0Id, email, currentUser);

            _logger.LogInformation(
                "Authenticated User: {UserId} - {UserName}",
                currentUser.Id,
                currentUser.UserName);
        }
        catch (UnauthorizedAccessException ex)
        {
            _logger.LogWarning(ex.Message);
            await WriteUnauthorizedAsync(context, ex.Message);
            return;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "JWT authentication failed.");
            await WriteUnauthorizedAsync(context,
                "Authentication failed. Please try again.");
            return;
        }

        await _next(context);
    }

    private static (string auth0Id, string email) ExtractClaims(JwtSecurityToken jwtToken)
    {
        var auth0Id = jwtToken.Claims
            .FirstOrDefault(c => c.Type == "sub")?.Value;

        var email = jwtToken.Claims
            .FirstOrDefault(c => c.Type == ClaimTypes.Email)?.Value;

        return (auth0Id ?? string.Empty, email ?? string.Empty);
    }

    private async Task FindAndFillUserAsync(
        GradeXDbContext dbContext,
        string auth0Id,
        string email,
        ICurrentUser currentUser)
    {
        var user = await dbContext.Users
            .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
            .FirstOrDefaultAsync(u => u.Email == email);

        if (user == null)
        {
            throw new UnauthorizedAccessException(
                "Your account is not registered in the system. Please contact the system administrator.");
        }

        var permissions = await dbContext.RolePermissions
            .Where(rp => user.UserRoles.Select(ur => ur.RoleId).Contains(rp.RoleId))
            .Include(rp => rp.Permission)
            .Select(rp => rp.Permission.code)
            .Distinct()
            .ToListAsync();

        var roles = user.UserRoles
            .Select(ur => ur.Role.Name)
            .Distinct()
            .ToList();

        // Save Auth0Id if first login
        if (string.IsNullOrEmpty(user.Auth0Id))
        {
            user.Auth0Id = auth0Id;
            dbContext.Users.Update(user);
            await dbContext.SaveChangesAsync();
        }

        // Populate Current User
        currentUser.Id = Guid.Parse(user.Id);
        currentUser.Auth0Id = user.Auth0Id;
        currentUser.UserName = user.UserName;
        currentUser.PermissionsList = permissions;
        currentUser.Roles = roles;
    }

    private static async Task WriteUnauthorizedAsync(
        HttpContext context,
        string message)
    {
        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
        context.Response.ContentType = "application/json";

        var response = new
        {
            success = false,
            message
        };

        await context.Response.WriteAsJsonAsync(response);
    }
}