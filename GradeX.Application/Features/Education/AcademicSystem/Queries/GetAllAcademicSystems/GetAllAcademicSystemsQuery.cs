using GradeX.Application.Features.Education.AcademicSubSystem.Dtos;
using GradeX.Application.Features.Education.AcademicSystem.Dtos;
using GradeX.Infrastructure.Repostories;

namespace GradeX.Application.Features.Education.AcademicSystem.Queries.GetAllAcademicSystems
{
    public class GetAllAcademicSystemsQuery : IRequest<Ardalis.Result.Result<GetallAcademicSubSystemResponse>>
    {
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }

    public class GetAllAcademicSystemsQueryHandler : IRequestHandler<GetAllAcademicSystemsQuery, Ardalis.Result.Result<GetallAcademicSubSystemResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetAllAcademicSystemsQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<Ardalis.Result.Result<GetallAcademicSubSystemResponse>> Handle(GetAllAcademicSystemsQuery request, CancellationToken cancellationToken)
        {
            var pagination = new PaginationResultDto();

            var items = _unitOfWork.Repository<Domain.Entities.Education.AcademicSystem>()
                .GetAllAsTracking(request.PageIndex, request.PageSize, ref pagination)
               .Select(academicSystem => new AcademicSubSystemResponse
               {
                   Id = academicSystem.Id,
                   Type = academicSystem.Type,
                   LKCountriesDto = academicSystem.AcademicSystemCountry
                    .Select(c => new LKCountriesDto
                    {
                        Id = c.lKCountries.Id,
                        ArabicName = c.lKCountries.ArabicName,
                        EnglishName = c.lKCountries.EnglishName,
                        AreaCode = c.lKCountries.AreaCode,
                        CountryCode = c.lKCountries.CountryCode,
                        flag = c.lKCountries.flag
                    }).ToList(),
                   AcademicSubSystemDto = academicSystem.AcademicsystemSubSystem
                    .Select(s => new AcademicSubSystemDto
                    {
                        Id = s.AcademicSubSystem.Id,
                        NameAr = s.AcademicSubSystem.NameAr,
                        NameEn = s.AcademicSubSystem.NameEn
                    }).ToList()
               }).ToList();



            if (!items.Any())
                return Ardalis.Result.Result.Error("NOT_FOUND");


            var response = new GetallAcademicSubSystemResponse
            {
                AcademicSubSystemResponse = items,
                TotalItems = pagination.TotalItems,
                TotalPages = pagination.TotalPages,
                PageIndex = pagination.PageIndex,
                PageSize = pagination.PageSize
            };

            return Ardalis.Result.Result.Success(response, "RETRIEVED_SUCCESSFULLY");
        }
    }

}
