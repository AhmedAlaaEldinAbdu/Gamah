using Ardalis.Result;
using GradeX.Application.Features.LookUps.Dtos;

namespace GradeX.Application.Features.LookUps.LKFacalities.Queries
{
    public class GetAllLKFacilitiesQuery : IRequest<Ardalis.Result.Result<List<Dtos.LKFacalitiesDto>>>{}
    public class GetAllLKFacilitiesQueryHandler(IUnitOfWork _unitOfWork) : IRequestHandler<GetAllLKFacilitiesQuery, Result<List<LKFacalitiesDto>>>
    {
        public async Task<Result<List<LKFacalitiesDto>>> Handle(GetAllLKFacilitiesQuery request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.LKRepository<Domain.Entities.LookUps.LKFacilities>()
                .GetAllAsNoTracking(f => !f.IsDeleted)
                .Select(f => new LKFacalitiesDto
                {
                    Id = f.Id,
                    ArabicName = f.ArabicName,
                    EnglishName = f.EnglishName,
                    Description = f.Description,
                    ImageUrl = f.ImageUrl
                })
                .ToListAsync(cancellationToken);
            if (entity == null || !entity.Any())
                return Ardalis.Result.Result.Error("NOT_FOUND");

            return Ardalis.Result.Result.Success(entity, "RETRIEVED_SUCCESSFULLY");
        }
    }
}
