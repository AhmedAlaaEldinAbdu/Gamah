

using GradeX.Domain.Common;
using GradeX.Infrastructure.Repostories;

namespace GradeX.Infrastructure.UnitOfWorks
{
    public interface IUnitOfWork : IDisposable
    {
        IGRepository<TEntity> Repository<TEntity>() where TEntity : BaseAuditableEntity;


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
