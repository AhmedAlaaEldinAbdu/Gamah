public class GetAllCountriesQuery : IRequest<ResponseResult<List<CountriesDto>>>
{
    public string Language { get; set; } = "ar";

}

public class GetAllCountriesHandler(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> _localizer)
    : IRequestHandler<GetAllCountriesQuery, ResponseResult<List<CountriesDto>>>
{

    public async Task<ResponseResult<List<CountriesDto>>> Handle(GetAllCountriesQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var lang = request.Language?.ToLower() ?? "ar";
            var countries = await unitOfWork.LKRepository<GradeX.Domain.Entities.LookUps.LKCountries>()
             .GetAllNoTracking()
            .Select(country => new CountriesDto
            {
                Id = country.Id,
                Name = lang == "en" ? country.EnglishName : country.ArabicName,
                AreaCode = country.AreaCode,
                CountryCode = country.CountryCode,
                flag = country.flag,
                Regions = country.Regions
                                .Select(region => new Regiondtos
                                {
                                    Id = region.Id,
                                    Name = lang == "en" ? region.EnglishName : region.ArabicName,
                                    Cities = region.Cities
                                        .Select(city => new Citydtos
                                        {
                                            Id = city.Id,
                                            Name = lang == "en" ? city.EnglishName : city.ArabicName
                                        }).ToList()
                                }).ToList()
            }).ToListAsync(cancellationToken);


            if (countries == null || !countries.Any())
                return ResponseResult<List<CountriesDto>>.Error(_localizer["NOT_FOUND"]);

            return ResponseResult<List<CountriesDto>>.Success(countries, "");
        }
        catch (Exception ex)
        {
            return ResponseResult<List<CountriesDto>>.Error(ex.Message);

        }
    }
}

