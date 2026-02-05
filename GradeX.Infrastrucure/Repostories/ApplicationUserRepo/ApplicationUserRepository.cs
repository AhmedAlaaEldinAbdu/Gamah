using GradeX.Domain.Entities.UserManagement;
using GradeX.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace GradeX.Infrastructure.Repostories.ApplicationUserRepo
{
    public class ApplicationUserRepository : IApplicationUserRepository<ApplicationUser>
    {
        private readonly GradeXDbContext _dbContext;

        public ApplicationUserRepository(GradeXDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public virtual async Task<ApplicationUser?> GetUserByIdAsync(Guid id)
            => await _dbContext.Set<ApplicationUser>().FirstOrDefaultAsync(u => Guid.Parse(u.Id) == id);
    }
}
