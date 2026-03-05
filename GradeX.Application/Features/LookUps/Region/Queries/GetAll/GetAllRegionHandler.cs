
namespace GradeX.Application.Features.Regions.Queries.GetAll
{
    public class GetAllRegionHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer) : IRequestHandler<GetAllRegionsQuery, Ardalis.Result.Result<GetAllRegionDto>>
    {


        public async Task<Ardalis.Result.Result<GetAllRegionDto>> Handle(GetAllRegionsQuery request, CancellationToken cancellationToken)
        {
            var pagination = new PaginationResultDto();

            var items = _unitOfWork.LKRepository<Region>()
                       .GetAllAsTracking(
                                    x => (!request.CountryId.HasValue || x.LKCountryId == request.CountryId),
                                     request.PageIndex, request.PageSize, ref pagination)
                      .Select(x => new RegionDto
                      {
                          Id = x.Id,
                          ArabicName = x.ArabicName,
                          EnglishName = x.EnglishName,
                          CountryId = x.LKCountryId,
                          CountryArabicName = x.LKCountry.ArabicName ?? "",
                          CountryEnglishName = x.LKCountry.EnglishName ?? "",
                          AreaCode = x.LKCountry.AreaCode ?? "",
                          CountryCode = x.LKCountry.CountryCode ?? "",
                          flag = x.LKCountry.flag ?? "",

                      })
                        .ToList();



            if (!items.Any())
                return Ardalis.Result.Result.Error(_localizer["NOT_FOUND"]);


            var response = new GetAllRegionDto
            {
                RegionDto = items,
                TotalItems = pagination.TotalItems,
                TotalPages = pagination.TotalPages,
                PageIndex = pagination.PageIndex,
                PageSize = pagination.PageSize
            };

            return Ardalis.Result.Result.Success(response, _localizer["RETRIEVED_SUCCESSFULLY"]);
        }
    }

}