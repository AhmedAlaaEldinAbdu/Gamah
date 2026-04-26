using GradeX.Domain.Entities.UserManagement;
using GradeX.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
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
        public async Task<List<TValue>> GetListOfValuesAsync<TValue>(
    Expression<Func<T, bool>> predicate,
    Expression<Func<T, TValue>> selector,
    bool isDistinct = false)
        {
            var query = _dbContext.Set<T>()
                .Where(predicate)
                .Select(selector);

            if (isDistinct)
                query = query.Distinct();

            return await query.ToListAsync();
        }
        public async Task<TId?> GetSelrctorAsync<TId>(
    Expression<Func<T, bool>> predicate,
    Expression<Func<T, TId>> selector)
        {
            return await _dbContext.Set<T>()
                .Where(predicate)
                .Select(selector)
                .FirstOrDefaultAsync();
        }
        public async Task<int> CountAsync(Expression<Func<T, bool>> predicate, CancellationToken cancellationToken = default)
        {
            return await _dbContext
                .Set<T>()
                .CountAsync(predicate, cancellationToken);
        }
        public async Task<int> UpdateAsync(
    Expression<Func<T, bool>> predicate,
    Expression<Func<SetPropertyCalls<T>, SetPropertyCalls<T>>> setPropertyCalls)
        {
            return await _dbContext.Set<T>()
                .Where(predicate)
                .ExecuteUpdateAsync(setPropertyCalls);
        }
        public async Task<int> UpdateRangeAsync(
    Expression<Func<T, bool>> predicate,
    Expression<Func<SetPropertyCalls<T>, SetPropertyCalls<T>>> setPropertyCalls)
        {
            return await _dbContext.Set<T>()
                .Where(predicate)
                .ExecuteUpdateAsync(setPropertyCalls);
        }
        public async Task<int> DeleteAsync(Expression<Func<T, bool>> predicate)
        {
            return await _dbContext.Set<T>()
                .Where(predicate)
                .ExecuteDeleteAsync();
        }
        public async Task<int> DeleteRangeAsync(Expression<Func<T, bool>> predicate)
        {
            return await _dbContext.Set<T>()
                .Where(predicate)
                .ExecuteDeleteAsync();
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
        public virtual IQueryable<T> GetAllAsNoTracking(Expression<Func<T, bool>> where, int pageNumber, int pageSize, ref PaginationResultDto responseDto, Expression<Func<T, object>> order, bool orderDesc)
        {
            if (pageNumber <= 0)
            {
                pageNumber = 1;
            }

            if (pageSize <= 0)
            {
                pageSize = 10;
            }

            int count = 0;

            if (orderDesc)
            {
                var data = _dbContext.Set<T>()
                    .AsNoTracking()
                    .Where(where)
                    .OrderByDescending(order)
                    .AsQueryable();

                var items = data.Skip((pageNumber - 1) * pageSize).Take(pageSize).AsQueryable();

                count = data.Count();

                responseDto.PageIndex = pageNumber;
                responseDto.PageSize = pageSize;
                responseDto.TotalItems = count;
                responseDto.TotalPages = (int)Math.Ceiling(count / (double)pageSize);

                return items;
            }
            else
            {
                var data = _dbContext.Set<T>()
                    .AsNoTracking()
                    .Where(where)
                    .OrderBy(order)
                    .AsQueryable();

                var items = data.Skip((pageNumber - 1) * pageSize).Take(pageSize).AsQueryable();

                count = data.Count();

                responseDto.PageIndex = pageNumber;
                responseDto.PageSize = pageSize;
                responseDto.TotalItems = count;
                responseDto.TotalPages = (int)Math.Ceiling(count / (double)pageSize);

                return items;
            }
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
        public virtual IQueryable<T> GetAllAsTracking<TKey>(
        Expression<Func<T, bool>> where,
        int pageNumber,
        int pageSize,
        ref PaginationResultDto responseDto,
        Expression<Func<T, TKey>>? orderBy = null,
        bool descending = false)
        {
            // ✅ تأكيد القيم الافتراضية للصفحات
            if (pageNumber <= 0)
                pageNumber = 1;

            if (pageSize <= 0)
                pageSize = 10;

            // ✅ إنشاء الاستعلام الأساسي
            var query = _dbContext.Set<T>()
                .Where(where)
                .AsQueryable();

            // ✅ الترتيب (لو اتبعت OrderBy)
            if (orderBy != null)
            {
                query = descending
                    ? query.OrderByDescending(orderBy)
                    : query.OrderBy(orderBy);
            }
            else
            {
                // ترتيب افتراضي لتثبيت النتائج بين الصفحات
                query = query.OrderBy(e => e.GetHashCode());
            }

            // ✅ حساب عدد العناصر الكلي
            var count = query.Count();

            // ✅ تطبيق Pagination
            var items = query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .AsQueryable();

            // ✅ تعبئة بيانات الـ Pagination
            responseDto.PageIndex = pageNumber;
            responseDto.PageSize = pageSize;
            responseDto.TotalItems = count;
            responseDto.TotalPages = (int)Math.Ceiling(count / (double)pageSize);

            return items;
        }

        public virtual IQueryable<T> GetAll<TKey>(
        Expression<Func<T, bool>> where,
        int pageNumber,
        int pageSize,
        ref PaginationResultDto responseDto,
        Expression<Func<T, TKey>>? orderBy = null,
        bool descending = false)
        {
            if (pageNumber <= 0)
                pageNumber = 1;

            if (pageSize <= 0)
                pageSize = 10;

            var query = _dbContext.Set<T>()
                .Where(where)
                .AsQueryable();

            // ✅ Apply ordering if provided
            if (orderBy != null)
            {
                query = descending
                    ? query.OrderByDescending(orderBy)
                    : query.OrderBy(orderBy);
            }

            var count = query.Count();

            var items = query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .AsQueryable();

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