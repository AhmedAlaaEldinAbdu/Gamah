using GradeX.Domain.Common;
using GradeX.Infrastructure.Data;
using GradeX.Infrastructure.Data.Interceptors;
using GradeX.Infrastructure.Repostories;
using GradeX.Infrastructure.Repostories.ApplicationUserRepo;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using System.Collections;

namespace GradeX.Infrastructure.UnitOfWorks
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly GradeXDbContext _context;
        private IDbContextTransaction _transaction;
        private readonly ICurrentUser _user;
        public UnitOfWork(GradeXDbContext context, ICurrentUser user)
        {
            _context = context;
            repoistories = new Hashtable();
            _user = user;
        }
        Hashtable repoistories;  
        public IGRepository<TEntity> Repository<TEntity>() where TEntity : BaseAuditableEntity
        {
            var key = typeof(TEntity).Name;
            if (!repoistories.ContainsKey(key))
            {
                var repository = new GRepository<TEntity>(_context);
                repoistories.Add(key, repository);
            }
            return repoistories[key] as IGRepository<TEntity>;
        }
        public IGRepository<TEntity> LKRepository<TEntity>() where TEntity : BaseLookupEntity
        {
            var key = typeof(TEntity).Name;
            if (!repoistories.ContainsKey(key))
            {
                var repository = new GRepository<TEntity>(_context);
                repoistories.Add(key, repository);
            }
            return repoistories[key] as IGRepository<TEntity>;


        }
        public IApplicationUserRepository<TEntity> UserRepository<TEntity>() where TEntity : IdentityUser
        {
            var key = typeof(TEntity).Name;
            if (!repoistories.ContainsKey(key))
            {
                var repository = new ApplicationUserRepository<TEntity>(_context);
                repoistories.Add(key, repository);
            }
            return repoistories[key] as IApplicationUserRepository<TEntity>;
        }

        #region Transaction
        public void BeginTransaction() => _transaction = _context.Database.BeginTransaction();
        public async Task BeginTransactionAsync() => _transaction = await _context.Database.BeginTransactionAsync();
        public void Commit() => _transaction.Commit();
        public async Task CommitAsync() => await _transaction.CommitAsync();
        public void Rollback() => _transaction?.Rollback();
        public async Task RollbackAsync() => await _transaction.RollbackAsync();

        public void Dispose()
        {
            _transaction?.Dispose();
            _context.Dispose();
        }
        public async Task DisposeAsync()
        {
            await _transaction.DisposeAsync();
            await _context.DisposeAsync();
        }
        #endregion
        #region SaveChanges
        public void SaveChanges()
        {
            try
            {
                if (_context == null) return;

                foreach (var entry in _context.ChangeTracker.Entries<BaseAuditableEntity>())
                {
                    if (entry.State is EntityState.Added or EntityState.Modified || entry.HasChangedOwnedEntities())
                    {
                        if (entry.State == EntityState.Added)
                        {
                            entry.Entity.CreatedById = _user.Id;
                            entry.Entity.Created = DateTime.Now;
                        }
                        if (entry.State == EntityState.Modified)
                        {
                            entry.Entity.LastModifiedById = _user.Id;
                            entry.Entity.LastModified = DateTime.Now; ;
                        }
                    }
                }
                if (_context.Database.CurrentTransaction == null)
                    BeginTransaction();
                _context.SaveChanges();
                //Commit();
            }
            catch (Exception ex)
            {
                Rollback();
                throw ex;

            }

        }

        public async Task SaveChangesAsync()
        {
            try
            {
                if (_context == null) return;

                foreach (var entry in _context.ChangeTracker.Entries<BaseAuditableEntity>())
                {
                    if (entry.State is EntityState.Added or EntityState.Modified || entry.HasChangedOwnedEntities())
                    {
                        if (entry.State == EntityState.Added)
                        {
                            entry.Entity.CreatedById = _user.Id;
                            entry.Entity.Created = DateTime.Now;
                        }
                        if (entry.State == EntityState.Modified)
                        {
                            entry.Entity.LastModifiedById = _user.Id;
                            entry.Entity.LastModified = DateTime.Now;
                        }
                    }
                }

                if (_context.Database.CurrentTransaction == null)
                    await BeginTransactionAsync();

                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                await RollbackAsync();
                throw;
            }
        }

        #endregion
    }
}
