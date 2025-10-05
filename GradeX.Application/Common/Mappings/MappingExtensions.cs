using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using GradeX.Application.Common.Models;
using AutoMapper;

namespace Rega.GradeX.Application.Common.Mappings
{
    public static class MappingExtensions
    {
        public static Task<List<TDestination>> ProjectToListAsync<TDestination>
            (this IQueryable queryable, IConfigurationProvider configuration) where TDestination : class
            => queryable.ProjectTo<TDestination>(configuration).AsNoTracking().ToListAsync();
    }
}
