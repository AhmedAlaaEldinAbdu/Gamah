using Ardalis.Result;
using GradeX.Application.Common.Response;


    public class GetAllCountriesQuery : IRequest<ResponseResult<List<CountriesDto>>>
    {
    public string Language { get; set; } = "ar";

}

public class GetAllCountriesHandler(IUnitOfWork unitOfWork, IMapper mapper) : IRequestHandler<GetAllCountriesQuery, ResponseResult<List<CountriesDto>>>
    {

        public async Task<ResponseResult<List<CountriesDto>>> Handle(GetAllCountriesQuery request, CancellationToken cancellationToken)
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
                    return ResponseResult<List<CountriesDto>>.Error("NO_COUNTRY_FOUND");

                return ResponseResult<List<CountriesDto>>.Success(countries,"");
            }
            catch (Exception ex)
            {
                return ResponseResult<List<CountriesDto>>.Error(ex.Message);

            }
        }
    }

