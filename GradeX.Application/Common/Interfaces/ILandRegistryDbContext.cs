using GradeX.Domain.Entities.UserManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace Rega.GradeX.Application.Common.Interfaces
{
    public interface IGradeXDbContext
    {
        DbSet<ApplicationUser> Users { get; set; }
        DbSet<ApplicationRole> Roles { get; set; }
        DbSet<Permission> Permissions { get; set; }
        DbSet<RolePermission> RolePermissions { get; set; }



        Task<int> SaveChangesAsync(CancellationToken cancellationToken);

        DbSet<T> Set<T>(IGradeXDbContext dbContext) where T : class;

        Task<IDbContextTransaction> BeginTransactionAsync(CancellationToken cancellationToken = default);

        IDbContextTransaction BeginTransaction();
    }
}
