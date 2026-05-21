namespace GradeX.Domain.Entities.UserManagement;

public class Permission : BaseAuditableEntity
{
    public string code { get; set; }
    public PermissionType Category { get; set; }
    public string ArabicName { get; set; }
    public string EnglishName { get; set; }
    public PermissionScope Scope { get; set; }


}