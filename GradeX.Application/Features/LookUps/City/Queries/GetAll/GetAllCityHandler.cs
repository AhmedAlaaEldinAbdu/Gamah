
namespace GradeX.Application.Features.Citys.Queries.GetAll
{
    public class GetAllCityHandler(IUnitOfWork _unitOfWork) : IRequestHandler<GetAllCitysQuery, Ardalis.Result.Result<GetAllCityDto>>
    {


        public async Task<Ardalis.Result.Result<GetAllCityDto>> Handle(GetAllCitysQuery request, CancellationToken cancellationToken)
        {
            var pagination = new PaginationResultDto();

            var items = _unitOfWork.LKRepository<City>()
                    .GetAllAsTracking(
                         x => (!request.RegionId.HasValue || x.RegionId == request.RegionId),
                         request.PageIndex, request.PageSize, ref pagination)
                  .Select(x => new CityDto
                  {
                      Id = x.Id,
                      ArabicName = x.ArabicName,
                      EnglishName = x.EnglishName,
                      RegionId = x.RegionId,
                      RegionArabicName = x.Region.ArabicName ?? "",
                      RegionEnglishName = x.Region.EnglishName ?? ""
                  })
                    .ToList();



            if (!items.Any())
                return Ardalis.Result.Result.Error("NOT_FOUND");


            var response = new GetAllCityDto
            {
                CityDto = items,
                TotalItems = pagination.TotalItems,
                TotalPages = pagination.TotalPages,
                PageIndex = pagination.PageIndex,
                PageSize = pagination.PageSize
            };

            return Ardalis.Result.Result.Success(response, "RETRIEVED_SUCCESSFULLY");
        }
    }

}