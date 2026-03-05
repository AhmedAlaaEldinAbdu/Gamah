using Ardalis.Result;
using GradeX.Application.Features.LookUps.Dtos;

namespace GradeX.Application.Features.LookUps.LKFacalities.Queries
{
    public class GetAllLKFacilitiesQuery : IRequest<Ardalis.Result.Result<List<Dtos.LKFacalitiesDto>>>{}
    public class GetAllLKFacilitiesQueryHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<GetAllLKFacilitiesQuery, Result<List<LKFacalitiesDto>>>
    {
        public async Task<Result<List<LKFacalitiesDto>>> Handle(GetAllLKFacilitiesQuery request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.LKRepository<Domain.Entities.LookUps.LKFacilities>()
                .GetAllAsNoTracking(f => !f.IsDeleted)
                .ToListAsync(cancellationToken); // نجلب البيانات كلها أولاً

            var distinctEntity = entity
                .GroupBy(f => f.ArabicName) // التكرار على حسب الاسم العربي فقط
                .Select(g => g.First())     // ناخد أول عنصر من كل مجموعة
                .Select(f => new LKFacalitiesDto
                {
                    Id = f.Id,
                    ArabicName = f.ArabicName,
                    EnglishName = f.EnglishName,
                    Description = f.Description,
                    ImageUrl = f.ImageUrl
                })
                .ToList();

            if (!distinctEntity.Any())
                return Ardalis.Result.Result.Error(_localizer["NOT_FOUND"]);

            return Ardalis.Result.Result.Success(distinctEntity, _localizer["RETRIEVED_SUCCESSFULLY"]);


        }

    }
}
