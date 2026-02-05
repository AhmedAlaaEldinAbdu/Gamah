

using GradeX.Domain.Common;
using GradeX.Infrastructure.Repostories;
using GradeX.Infrastructure.Repostories.ApplicationUserRepo;
using Microsoft.AspNetCore.Identity;

namespace GradeX.Infrastructure.UnitOfWorks
{
    public interface IUnitOfWork : IDisposable
    {
        IGRepository<TEntity> Repository<TEntity>() where TEntity : BaseAuditableEntity;
        IApplicationUserRepository<TEntity> UserRepository<TEntity>() where TEntity : IdentityUser;
        IGRepository<TEntity> LKRepository<TEntity>() where TEntity : BaseLookupEntity;

        #region Transaction
void BeginTransaction();
        void Commit();
        void Rollback();
        Task BeginTransactionAsync();
        Task CommitAsync();
        Task RollbackAsync();
        #endregion

        #region SaveChanges
        Task SaveChangesAsync();
        void SaveChanges();
        #endregion
    }
}
