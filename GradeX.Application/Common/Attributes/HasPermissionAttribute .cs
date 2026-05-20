using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

public class HasPermissionAttribute : Attribute, IAuthorizationFilter
{
    private readonly string _permission;

    public HasPermissionAttribute(string permission)
    {
        _permission = permission;
    }

    public void OnAuthorization(AuthorizationFilterContext context)
    {
        var currentUser = context.HttpContext.RequestServices
            .GetService(typeof(ICurrentUser)) as ICurrentUser;

        if (currentUser is null)
        {
            context.Result = new UnauthorizedResult();
            return;
        }

        // Super Admin Bypass
        if (currentUser.Roles?.Contains("SuperAdmin") == true)
        {
            return;
        }

        // Permissions Check
        if (currentUser.PermissionsList == null ||
            !currentUser.PermissionsList.Contains(_permission))
        {
            context.Result = new ObjectResult(new
            {
                Success = false,
                Message = "Forbidden"
            })
            {
                StatusCode = StatusCodes.Status403Forbidden
            };
        }
    }
}