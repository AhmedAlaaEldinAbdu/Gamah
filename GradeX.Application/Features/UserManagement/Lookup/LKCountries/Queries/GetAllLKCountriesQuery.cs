using Ardalis.Result;

namespace GradeX.Application.Features.UserManagement.Lookup.LKCountries.Queries
{
    public class GetAllLKCountriesQuery : IRequest<Result<List<LKCountriesDto>>>
    {
    }

    public class GetAllLKCountriesHandler(IUnitOfWork unitOfWork, IMapper mapper) : IRequestHandler<GetAllLKCountriesQuery, Result<List<LKCountriesDto>>>
    {

        public async Task<Result<List<LKCountriesDto>>> Handle(GetAllLKCountriesQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var countries = unitOfWork.LKRepository<Domain.Entities.LookUps.LKCountries>().GetAllNoTracking()
                    .Select(X => new LKCountriesDto
                    {
                        Id = X.Id,
                        ArabicName = X.ArabicName,
                        EnglishName = X.EnglishName,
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
}
