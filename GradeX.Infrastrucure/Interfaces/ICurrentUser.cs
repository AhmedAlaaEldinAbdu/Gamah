public interface ICurrentUser
{
    public Guid Id { get; set; }
    public Guid? SchoolBranchId { get; set; }
    public string Auth0Id { get; set; }
    public string UserName { get; set; }
    public List<string> PermissionsList { get; set; }
    public List<string> Roles { get; set; }
}

