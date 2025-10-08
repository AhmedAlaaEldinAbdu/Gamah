using AutoMapper;
using GradeX.Application.Common.Models;
using GradeX.Application.Features.UserManagement.Lookup.LKCountries.Dto;
using GradeX.Infrastructure.UnitOfWorks;
using MediatR;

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
                    return Result.Failure<List<LKCountriesDto>>(Error.NotFound("No countries found."));

                return Result.Success(countries);
            }
            catch (Exception ex) 
            {
                return Result.Failure<List<LKCountriesDto>>(Error.InternalServerError(ex.Message));

            }
        }
    }
}
