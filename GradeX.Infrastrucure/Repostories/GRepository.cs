
using GradeX.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GradeX.Infrastructure.Repostories
{
    public class GRepository<T> : IGRepository<T> where T : class
    {
        #region Vars / Props

        protected readonly GradeXDbContext _dbContext;

        #endregion

        #region Constructor(s)
        public GRepository(GradeXDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        #endregion




        #region Actions

        public virtual async Task<T> GetByIdAsync<TKey>(TKey id)
        {
            return await _dbContext.Set<T>().FindAsync(id);
        }


        public virtual async Task<bool> ExistsAsync(Expression<Func<T, bool>> predicate)
        {
            return await _dbContext.Set<T>().AnyAsync(predicate);
        }

        // ✅ (Optional) check by Id directly
        public virtual async Task<bool> ExistsAsync(Guid id)
        {
            // this assumes your entity has a property named "Id"
            return await _dbContext.Set<T>().AnyAsync(e => EF.Property<Guid>(e, "Id") == id);
        }
        public virtual IQueryable<T> GetAllNoTracking()
        {
            return _dbContext.Set<T>().AsNoTracking().AsQueryable();
        }


        public virtual async Task AddRangeAsync(ICollection<T> entities)
        {
            await _dbContext.Set<T>().AddRangeAsync(entities);
        }
        public virtual async Task AddAsync(T entity)
        {
            await _dbContext.Set<T>().AddAsync(entity);
        }

        public virtual async Task UpdateAsync(T entity)
        {
            //_dbContext.Entry<T>(entity).State = EntityState.Detached;
            _dbContext.Set<T>().Update(entity);
        }

        public virtual async Task DeleteAsync(T entity)
        {
            var trackedEntity = _dbContext.Set<T>().Local.FirstOrDefault(e => e == entity);
            if (trackedEntity == null)
            {
                var idProperty = _dbContext.Entry(entity).Property("Id").CurrentValue;
                var existing = await _dbContext.Set<T>().FindAsync(idProperty);
                if (existing == null)
                    return;

                _dbContext.Set<T>().Remove(existing);
            }
            else
            {
                _dbContext.Set<T>().Remove(trackedEntity);
            }
        }

        public virtual async Task DeleteRangeAsync(ICollection<T> entities)
        {
       
            _dbContext.Set<T>().RemoveRange(entities);
            await _dbContext.SaveChangesAsync();
        }
        public virtual IQueryable<T> GetAllAsNoTracking(Expression<Func<T, bool>> where)
        {
            return _dbContext.Set<T>().AsNoTracking()
                .Where(where).AsQueryable();
        }
        public virtual IQueryable<T> GetAllAsNoTracking(Expression<Func<T, bool>> where, int pageNumber, int pageSize, ref PaginationResultDto responseDto)
        {
            if (pageNumber <= 0)
            {
                pageNumber = 1;
            }

            if (pageSize <= 0)
            {
                pageSize = 10;
            }
            var data = _dbContext.Set<T>().AsNoTracking()
                .Where(where).AsQueryable();
            var items = data.Skip((pageNumber - 1) * pageSize).Take(pageSize).AsQueryable();
            var count = data.Count();

            responseDto.PageIndex = pageNumber;
            responseDto.PageSize = pageSize;
            responseDto.TotalItems = count;
            responseDto.TotalPages = (int)Math.Ceiling(count / (double)pageSize);

            return items;
        }
        public virtual IQueryable<T> GetAllAsNoTracking(int pageNumber, int pageSize, ref PaginationResultDto responseDto)
        {
            if (pageNumber <= 0)
            {
                pageNumber = 1;
            }

            if (pageSize <= 0)
            {
                pageSize = 10;
            }

            var data = _dbContext.Set<T>().AsNoTracking().AsQueryable();
            var items = data.Skip((pageNumber - 1) * pageSize).Take(pageSize).AsQueryable();
            var count = data.Count();

            responseDto.PageIndex = pageNumber;
            responseDto.PageSize = pageSize;
            responseDto.TotalItems = count;
            responseDto.TotalPages = (int)Math.Ceiling(count / (double)pageSize);

            return items;
        }
        public virtual IQueryable<T> GetAllAsTracking(Expression<Func<T, bool>> where)
        {
            return _dbContext.Set<T>().Where(where).AsQueryable();
        }
        public virtual IQueryable<T> GetAllAsTracking(Expression<Func<T, bool>> where, int pageNumber, int pageSize, ref PaginationResultDto responseDto)
        {
            if (pageNumber <= 0)
            {
                pageNumber = 1;
            }

            if (pageSize <= 0)
            {
                pageSize = 10;
            }
            var data = _dbContext.Set<T>()
                .Where(where).AsQueryable();
            var items = data.Skip((pageNumber - 1) * pageSize).Take(pageSize).AsQueryable();
            var count = data.Count();

            responseDto.PageIndex = pageNumber;
            responseDto.PageSize = pageSize;
            responseDto.TotalItems = count;
            responseDto.TotalPages = (int)Math.Ceiling(count / (double)pageSize);

            return items;
        }
        public virtual IQueryable<T> GetAllAsTracking(int pageNumber, int pageSize, ref PaginationResultDto responseDto)
        {
            if (pageNumber <= 0)
            {
                pageNumber = 1;
            }

            if (pageSize <= 0)
            {
                pageSize = 10;
            }

            var data = _dbContext.Set<T>().AsQueryable();
            var items = data.Skip((pageNumber - 1) * pageSize).Take(pageSize).AsQueryable();
            var count = data.Count();

            responseDto.PageIndex = pageNumber;
            responseDto.PageSize = pageSize;
            responseDto.TotalItems = count;
            responseDto.TotalPages = (int)Math.Ceiling(count / (double)pageSize);

            return items;
        }
        public virtual IQueryable<T> GetAllAsTracking()
        {
            return _dbContext.Set<T>().AsQueryable();
        }

        public virtual async Task UpdateRangeAsync(ICollection<T> entities)
        {
            _dbContext.Set<T>().UpdateRange(entities);
            await _dbContext.SaveChangesAsync();
        }
        #endregion
    }
}
