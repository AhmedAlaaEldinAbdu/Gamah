using GradeX.Application.Common.Response.Exceptions;

namespace GradeX.Application.Features.Teachers.Query.AppConfig
{
    public class GetAppConfigHandler(IUnitOfWork _unitOfWork) :
    IRequestHandler<GetAppConfigQuery, TeacherResponseResult<GetAppConfigResponse>>
    {
        public async Task<TeacherResponseResult<GetAppConfigResponse>> Handle(
            GetAppConfigQuery request,
            CancellationToken cancellationToken)
        {
            var lang = request.Language?.ToLower() ?? "ar";

            // LKCountries
            var countries = _unitOfWork
                .LKRepository<GradeX.Domain.Entities.LookUps.LKCountries>()
                .GetAllAsNoTracking(x => true)
                .Select(x => new AppConfigCountryDto
                {
                    Id = x.Id,
                    Name = lang == "en" ? x.EnglishName : x.ArabicName,
                     AreaCode = x.AreaCode,
                    CountryCode = x.CountryCode,
                    flag = x.flag,
                    Regions = x.Regions
                                .Select(region => new AppConfigRegionDto
                                {
                                    Id = region.Id,
                                    Name = lang == "en" ? region.EnglishName : region.ArabicName,
                                    Cities = region.Cities
                                        .Select(city => new AppConfigCityDto
                                        {
                                            Id = city.Id,
                                            Name = lang == "en" ? city.EnglishName : city.ArabicName
                                        }).ToList()
                                }).ToList()
                })
                .ToList();

            // Materials
            var materials = _unitOfWork
                .Repository<GradeX.Domain.Entities.Education.Material>()
                .GetAllAsNoTracking(x => x.IsSeed == true)
                .Select(x => new AppConfigMaterialDto
                {
                    Id = x.Id,
                    Name = lang == "en"? x.NameEn : x.Name
                })
                .ToList();

            if (!countries.Any() && !materials.Any())
                throw new NotFoundException("NOT_FOUND");

            var response = new GetAppConfigResponse
            {
                Countries = countries,
                Materials = materials
            };

            return TeacherResponseResult<GetAppConfigResponse>.Success(response, "");
        }
    }
}
