using Ardalis.Result;

namespace GradeX.Application.Features.School.School.Queries.GetAll
{
    public class GetAllSchoolLocationFiltersQuery : IRequest<Ardalis.Result.Result<SchoolLocationFiltersDto>>{}
    public class GetAllSchoolLocationFiltersQueryHandler(IUnitOfWork _unitOfWork)
    : IRequestHandler<GetAllSchoolLocationFiltersQuery, Ardalis.Result.Result<SchoolLocationFiltersDto>>
    {
        public async Task<Result<SchoolLocationFiltersDto>> Handle(GetAllSchoolLocationFiltersQuery request, CancellationToken cancellationToken)
        {
            var schoolRepo = _unitOfWork.Repository<Domain.Entities.School.School>();

            // نجيب كل المناطق والأحياء بدون تكرار
            var regions = await schoolRepo
                .GetAllAsNoTracking(s => true)
                .Select(s => s.Region)
                .Where(r => r != null && r != "")
                .Distinct()
                .ToListAsync();

            var neighborhoods = await schoolRepo
                .GetAllAsNoTracking(s => true)
                .Select(s => s.Neighborhood)
                .Where(n => n != null && n != "")
                .Distinct()
                .ToListAsync();

            var result = new SchoolLocationFiltersDto
            {
                Regions = regions,
                Neighborhoods = neighborhoods
            };

            return Ardalis.Result.Result.Success(result);
        }
    }
}
