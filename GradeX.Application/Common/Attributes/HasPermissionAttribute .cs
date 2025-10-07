using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using IAuthorizationFilter = Microsoft.AspNetCore.Mvc.Filters.IAuthorizationFilter;


public class HasPermissionAttribute(string permission) : AuthorizeAttribute, IAuthorizationFilter
{
    private readonly string _permission = permission;

    public void OnAuthorization(AuthorizationFilterContext context)
    {
        if (context.HttpContext.RequestServices.GetService(typeof(ICurrentUser)) is not ICurrentUser currentUser)
        {
            context.Result = new ForbidResult();
            return;
        }
        if (currentUser.Roles.Contains("SuperAdmin"))
        {
            // مفيش Forbid => يعني يدخل عادي
            return;
        }

        if (currentUser.PermissionsList == null || !currentUser.PermissionsList.Contains(_permission))
        {
            context.Result = new ForbidResult();
        }
    }
}
