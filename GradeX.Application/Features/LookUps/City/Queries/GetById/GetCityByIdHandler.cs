
namespace GradeX.Application.Features.Citys.Queries.GetById
{
    public class GetAcademicSystemByIdQueryHandler(IUnitOfWork _unitOfWork) : IRequestHandler<GetCityByIdQuery, Ardalis.Result.Result<CityDto>>
    {


        public async Task<Ardalis.Result.Result<CityDto>> Handle(GetCityByIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var entity = await _unitOfWork.LKRepository<City>()
                            .GetAllAsTracking(x => x.Id == request.Id)
                            .Select(x => new CityDto
                            {
                                Id=x.Id,
                                ArabicName = x.ArabicName,
                                EnglishName = x.EnglishName,
                                RegionId=x.RegionId,
                                RegionArabicName=x.Region.ArabicName??"",
                                RegionEnglishName=x.Region.EnglishName??""
                                

                            })
                            .FirstOrDefaultAsync(cancellationToken);






                if (entity == null)
                    return Ardalis.Result.Result.Error("NOT_FOUND");


                return Ardalis.Result.Result.Success(entity, "RETRIEVED_SUCCESSFULLY");
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }

}