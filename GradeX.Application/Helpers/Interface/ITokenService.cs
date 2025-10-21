using GradeX.Domain.Entities.UserManagement;

namespace GradeX.Application.Helpers.Interface
{
    public interface ITokenService
    {
         Task<string> GenerateJwtTokenAsync(ApplicationUser user);

    }
}
