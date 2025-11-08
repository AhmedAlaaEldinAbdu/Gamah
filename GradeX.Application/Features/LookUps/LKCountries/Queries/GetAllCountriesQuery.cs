using Ardalis.Result;


    public class GetAllCountriesQuery : IRequest<Result<List<CountriesDto>>>
    {
    public string Language { get; set; } = "ar";

}

public class GetAllCountriesHandler(IUnitOfWork unitOfWork, IMapper mapper) : IRequestHandler<GetAllCountriesQuery, Result<List<CountriesDto>>>
    {

        public async Task<Result<List<CountriesDto>>> Handle(GetAllCountriesQuery request, CancellationToken cancellationToken)
        {
            try
            {
            var lang = request.Language?.ToLower() ?? "ar";
            var countries = unitOfWork.LKRepository<GradeX.Domain.Entities.LookUps.LKCountries>().GetAllNoTracking()
                    .Select(X => new CountriesDto
                    {
                        Id = X.Id,
                        //ArabicName = X.ArabicName,
                        Name = lang == "en" ? X.EnglishName : X.ArabicName,
                        AreaCode = X.AreaCode,
                        CountryCode = X.CountryCode,
                        flag = X.flag,

                    }).ToList();

                if (countries == null || !countries.Any())
                    return Result.NotFound("NO_COUNTRY_FOUND");

                return Result.Success(countries,"");
            }
            catch (Exception ex)
            {
                return Result.Error(ex.Message);

            }
        }
    }

