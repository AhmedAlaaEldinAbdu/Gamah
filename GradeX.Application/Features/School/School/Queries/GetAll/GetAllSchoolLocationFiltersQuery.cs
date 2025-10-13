using Ardalis.Result;
using GradeX.Domain.Entities.School;

namespace GradeX.Application.Features.School.School.Queries.GetAll
{
    public class GetAllSchoolLocationFiltersQuery
        : IRequest<Result<List<SchoolLocationFiltersDto>>>
    { }
    public class GetAllSchoolLocationFiltersQueryHandler(IUnitOfWork _unitOfWork)
        : IRequestHandler<GetAllSchoolLocationFiltersQuery, Result<List<SchoolLocationFiltersDto>>>
    {
        public async Task<Result<List<SchoolLocationFiltersDto>>> Handle(GetAllSchoolLocationFiltersQuery request, CancellationToken cancellationToken)
        {
            var branchesRepo = _unitOfWork.Repository<SchoolBranches>();
            var countriesRepo = _unitOfWork.LKRepository<Domain.Entities.LookUps.LKCountries>();

            var query = from b in branchesRepo.GetAllAsNoTracking(x => !x.IsDeleted)
                        join c in countriesRepo.GetAllAsNoTracking(x => !x.IsDeleted)
                        on b.LKCountryId equals c.Id into countryGroup
                        from country in countryGroup.DefaultIfEmpty()
                        select new { b, country };

            var groupedData = await query
                .GroupBy(x => new { x.b.LKCountryId, CountryName = x.country.ArabicName })
                .Select(g => new SchoolLocationFiltersDto
                {
                    CountryId = g.Key.LKCountryId,
                    CountryName = g.Key.CountryName,
                    Regions = g
                        .Select(x => x.b.Region)
                        .Where(r => !string.IsNullOrEmpty(r))
                        .Distinct()
                        .ToList(),
                    Neighborhoods = g
                        .Select(x => x.b.Neighborhood)
                        .Where(n => !string.IsNullOrEmpty(n))
                        .Distinct()
                        .ToList()
                })
                .ToListAsync(cancellationToken);

            return Result.Success(groupedData);
        }
    }
}