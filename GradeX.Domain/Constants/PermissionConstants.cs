namespace GradeX.Domain.Constants;

public static class PermissionConstants
{
    public const string ForbidResult = "ForbidResult";
    public static class User
    {
        public const string View = "Users.View";
        public const string Create = "Users.Create";
        public const string Edit = "Users.Edit";
        public const string Delete = "Users.Delete";
        public const string AssignRole = "Users.AssignRole";
        public const string ViewPermissions = "Users.ViewPermissions";
    }

    public static class Role
    {
        public const string View = "Roles.View";
        public const string Create = "Roles.Create";
        public const string Edit = "Roles.Edit";
        public const string Delete = "Roles.Delete";
        public const string AssignPermission = "Roles.AssignPermission";
        public const string RemovePermission = "Roles.RemovePermission";
    }

    public static class PermissionTable
    {
        public const string View = "Permissions.View";
        public const string Create = "Permissions.Create";
        public const string Edit = "Permissions.Edit";
        public const string Delete = "Permissions.Delete";
    } 
    //public static class RealEstateRegistrarLicenses
    //{
    //    public const string View = "RealEstateRegistrarLicenses.View";
    //    public const string Create = "RealEstateRegistrarLicenses.Create";
    //    public const string Edit = "RealEstateRegistrarLicenses.Edit";
    //    public const string Delete = "RealEstateRegistrarLicenses.Delete";
    //}

}

