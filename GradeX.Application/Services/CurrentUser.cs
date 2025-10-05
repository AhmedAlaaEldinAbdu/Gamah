using Rega.Rega.GradeX.Application.Common.Interfaces;

namespace GradeX.Application.Services
{
    public class CurrentUser : ICurrentUser
    {
        public Guid Id { get; set; }
        public string Auth0Id { get; set; }
        public string UserName { get; set; }
        public List<string> PermissionsList { get; set; }
        public List<string> Roles { get; set; }
    }
}
 