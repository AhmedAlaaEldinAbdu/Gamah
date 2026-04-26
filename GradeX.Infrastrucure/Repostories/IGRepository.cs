using Microsoft.EntityFrameworkCore.Query;
using System.Linq.Expressions;

namespace GradeX.Infrastructure.Repostories
{
    public interface IGRepository<T> where T : class
    {
        Task<List<TValue>> GetListOfValuesAsync<TValue>(
    Expression<Func<T, bool>> predicate,
    Expression<Func<T, TValue>> selector,
    bool isDistinct = false);
        Task<TId?> GetSelrctorAsync<TId>(
    Expression<Func<T, bool>> predicate,
    Expression<Func<T, TId>> selector);
        Task<int> UpdateAsync(
    Expression<Func<T, bool>> predicate,
    Expression<Func<SetPropertyCalls<T>, SetPropertyCalls<T>>> setPropertyCalls);
        Task<int> UpdateRangeAsync(
    Expression<Func<T, bool>> predicate,
    Expression<Func<SetPropertyCalls<T>, SetPropertyCalls<T>>> setPropertyCalls);
        Task<int> DeleteRangeAsync(Expression<Func<T, bool>> predicate);
        Task<int> DeleteAsync(Expression<Func<T, bool>> predicate);
        Task DeleteRangeAsync(ICollection<T> entities);
        Task<T> GetByIdAsync<TKey>(TKey id);
        Task<bool> ExistsAsync(Expression<Func<T, bool>> predicate);
        Task<int> CountAsync(Expression<Func<T, bool>> predicate, CancellationToken cancellationToken = default);
        Task<bool> ExistsAsync(Guid id);
        IQueryable<T> GetAll<TKey>(
        Expression<Func<T, bool>> where,
        int pageNumber,
        int pageSize,
        ref PaginationResultDto responseDto,
        Expression<Func<T, TKey>>? orderBy = null,
        bool descending = false);
        Task AddAsync(T entity);
        Task AddRangeAsync(ICollection<T> entities);
        Task UpdateAsync(T entity);
        Task UpdateRangeAsync(ICollection<T> entities);
        Task DeleteAsync(T entity);
        IQueryable<T> GetAllNoTracking();
        IQueryable<T> GetAllAsTracking();
        IQueryable<T> GetAllAsTracking(Expression<Func<T, bool>> where);
        IQueryable<T> GetAllAsTracking(Expression<Func<T, bool>> where, int pageIndex, int pageSize, ref PaginationResultDto PaginationResultDto);
        IQueryable<T> GetAllAsTracking(int pageNumber, int pageSize, ref PaginationResultDto PaginationResultDto);
        IQueryable<T> GetAllAsNoTracking(Expression<Func<T, bool>> where);
        IQueryable<T> GetAllAsNoTracking(Expression<Func<T, bool>> where, int pageIndex, int pageSize, ref PaginationResultDto PaginationResultDto);
        IQueryable<T> GetAllAsNoTracking(int pageNumber, int pageSize, ref PaginationResultDto PaginationResultDto);
        IQueryable<T> GetAllAsNoTracking(Expression<Func<T, bool>> where, int pageNumber, int pageSize, ref PaginationResultDto responseDto, Expression<Func<T, object>> order, bool orderDesc);
    }
}
