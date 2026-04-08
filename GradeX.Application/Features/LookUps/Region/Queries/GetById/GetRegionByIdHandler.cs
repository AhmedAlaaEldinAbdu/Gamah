
namespace GradeX.Application.Features.Regions.Queries.GetById
{
    public class GetAcademicSystemByIdQueryHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer) : IRequestHandler<GetRegionByIdQuery, Ardalis.Result.Result<RegionDto>>
    {


        public async Task<Ardalis.Result.Result<RegionDto>> Handle(GetRegionByIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var entity = await _unitOfWork.LKRepository<Region>()
                            .GetAllAsTracking(x => x.Id == request.Id)
                            .Select(x => new RegionDto
                            {
                                Id = x.Id,
                                ArabicName = x.ArabicName,
                                EnglishName = x.EnglishName,
                                CountryId=x.LKCountryId,
                                CountryArabicName=x.LKCountry.ArabicName??"",
                                CountryEnglishName = x.LKCountry.EnglishName ?? "",
                                AreaCode = x.LKCountry.AreaCode ?? "",
                                CountryCode = x.LKCountry.CountryCode ?? "",
                                flag = x.LKCountry.flag ?? "",
                            })
                            .FirstOrDefaultAsync(cancellationToken);






                if (entity == null)
                    return Ardalis.Result.Result.Error(_localizer["NOT_FOUND"]);


                return Ardalis.Result.Result.Success(entity, _localizer["RETRIEVED_SUCCESSFULLY"]);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }

}