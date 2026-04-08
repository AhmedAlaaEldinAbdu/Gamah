using GradeX.Application.Features.LookUps.LKApplicationFeatures.Dtos;

namespace GradeX.Application.Features.LookUps.LKApplicationFeatures.Queries
{
    public class GetAllApplicationFeaturesQuery : IRequest<Ardalis.Result.Result<List<LKApplicationFeaturesDto>>>
    {
    }

    public class GetAllApplicationFeaturesQueryHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<GetAllApplicationFeaturesQuery, Ardalis.Result.Result<List<LKApplicationFeaturesDto>>>
    {

        public async Task<Ardalis.Result.Result<List<LKApplicationFeaturesDto>>> Handle(
            GetAllApplicationFeaturesQuery request,
            CancellationToken cancellationToken)
        {
            var items = await _unitOfWork.LKRepository<Domain.Entities.LookUps.LKApplicationFeatures>()
                .GetAllAsNoTracking(x=> x.IsDeleted == false)
                .Select(x => new LKApplicationFeaturesDto
                {
                    Id = x.Id,
                    NameAr = x.ArabicName,
                    NameEn = x.EnglishName
                })
                .ToListAsync(cancellationToken);

            if (items == null || !items.Any())
                return Ardalis.Result.Result.Error(_localizer["NOT_FOUND"]);

            return Ardalis.Result.Result.Success(items, _localizer["RETRIEVED_SUCCESSFULLY"]);
        }
    }
}
