using GradeX.Domain.Entities.UserManagement;
using GradeX.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace GradeX.Infrastructure.Repostories.ApplicationUserRepo
{
    public class ApplicationUserRepository<T> : IApplicationUserRepository<T> where T : class
    {
        private readonly GradeXDbContext _dbContext;

        public ApplicationUserRepository(GradeXDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public virtual async Task<ApplicationUser?> GetUserByIdAsync(Guid id)
        {
            var idString = id.ToString();
            return await _dbContext.Set<ApplicationUser>().FirstOrDefaultAsync(u => u.Id == idString);
        }
    }
}
