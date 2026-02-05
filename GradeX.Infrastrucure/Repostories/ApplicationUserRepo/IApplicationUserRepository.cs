using GradeX.Domain.Entities.UserManagement;

namespace GradeX.Infrastructure.Repostories.ApplicationUserRepo
{
    public interface IApplicationUserRepository<T> where T : class
    {
        Task<ApplicationUser?> GetUserByIdAsync(Guid id);
    }
}
