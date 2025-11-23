using Ardalis.Result;
using GradeX.Application.Common.Response;
using GradeX.Application.Features.LookUps.LKCountries.Dto;
using GradeX.Domain.Entities.LookUps.City;


    public class GetAllCountriesWithLeaveQuery : IRequest<ResponseResult<GetallCountriesWithLeaveDto>>
    {
    public int PageIndex { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}

public class GetAllCountriesWithLeaveHandler(IUnitOfWork unitOfWork, IMapper mapper) : IRequestHandler<GetAllCountriesWithLeaveQuery, ResponseResult<GetallCountriesWithLeaveDto>>
    {

        public async Task<ResponseResult<GetallCountriesWithLeaveDto>> Handle(GetAllCountriesWithLeaveQuery request, CancellationToken cancellationToken)
        {
            try
            {
            var pagination = new PaginationResultDto();

            var countries =  unitOfWork.LKRepository<GradeX.Domain.Entities.LookUps.LKCountries>()
                .GetAll (x=> true, request.PageIndex, request.PageSize, ref pagination,orderBy: x=>x.Leaves.Count(),descending: true)
                .Select(x=>new CountriesWithLeaveDto
                {
                    Id=x.Id,
                    NameAr=x.ArabicName,
                    NameEn=x.EnglishName,
                    LeaveCount=x.Leaves.Count()
                })
                .ToList();
                




            if (countries == null || !countries.Any())
                    return ResponseResult<GetallCountriesWithLeaveDto>.Error("NO_COUNTRY_FOUND");
            var response = new GetallCountriesWithLeaveDto
            {
                countriesWithLeaves = countries,
                TotalItems = pagination.TotalItems,
                TotalPages = pagination.TotalPages,
                PageIndex = pagination.PageIndex,
                PageSize = pagination.PageSize
            };

            return ResponseResult<GetallCountriesWithLeaveDto>.Success(response, "");
            }
            catch (Exception ex)
            {
                return ResponseResult<GetallCountriesWithLeaveDto>.Error(ex.Message);

            }
        }
    }

