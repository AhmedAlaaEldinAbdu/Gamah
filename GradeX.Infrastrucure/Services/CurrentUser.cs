using Microsoft.AspNetCore.Http;
using System.Security.Claims;

public class CurrentUser : ICurrentUser
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentUser(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    private ClaimsPrincipal? User => _httpContextAccessor.HttpContext?.User;

    public Guid Id
    {
        get => Guid.TryParse(User?.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : Guid.Empty;
        set { }
    }

    public Guid? SchoolBranchId
    {
        get
        {
            var schoolId = User?.FindFirstValue("school_branch_id");
            return Guid.TryParse(schoolId, out var id) ? id : null;
        }
        set { }
    }

    public string Auth0Id
    {
        get => User?.FindFirstValue("auth0_id") ?? string.Empty;
        set { }
    }

    public string UserName
    {
        get => User?.FindFirstValue("full_name") ?? string.Empty;
        set { }
    }

    public List<string> PermissionsList
    {
        get
        {
            // ✅ جلب الصلاحيات الخاصة بالمدرسة الحالية فقط
            var currentSchoolId = SchoolBranchId?.ToString() ?? "global";
            var permissions = User?.FindAll("permission")
                .Where(c => c.Value.EndsWith($":{currentSchoolId}") ||
                           c.Value.EndsWith(":global"))
                .Select(c => c.Value.Split(':')[0]) // استخراج اسم الصلاحية فقط
                .ToList() ?? new List<string>();

            return permissions;
        }
        set { }
    }

    public List<string> Roles
    {
        get => User?.FindAll(ClaimTypes.Role).Select(c => c.Value).ToList() ?? new List<string>();
        set { }
    }

    // ✅ طريقة مساعدة للتحقق من صلاحية معينة (اختياري)
    public bool HasPermission(string permissionCode)
    {
        return PermissionsList.Contains(permissionCode);
    }

    // ✅ طريقة مساعدة للتحقق من صلاحية لمدرسة محددة
    public bool HasPermissionForSchool(string permissionCode, Guid? schoolId)
    {
        var schoolKey = schoolId?.ToString() ?? "global";
        var requiredClaim = $"{permissionCode}:{schoolKey}";

        return User?.HasClaim("permission", requiredClaim) == true ||
               User?.HasClaim("permission", $"{permissionCode}:global") == true;
    }
}