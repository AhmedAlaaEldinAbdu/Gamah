using GradeX.Application.Features.Education.AcademicSubSystem.Dtos;
using GradeX.Application.Features.Education.AcademicSystem.Dtos;

namespace GradeX.Application.Features.Education.AcademicSystem.Queries.GetAllAcademicSystems
{
    public class GetAllAcademicSystemsQuery : IRequest<Ardalis.Result.Result<GetallAcademicSubSystemResponse>>
    {
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string? AcademicSubSystemName { get; set; }
        public string? NameAr { get; set; }
        public string? NameEn { get; set; }
        public Guid? SubsystemId { get; set; }
        public Guid? CountryId { get; set; }

        public Guid? SchoolBranchId { get; set; }


    }

    public class GetAllAcademicSystemsQueryHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<GetAllAcademicSystemsQuery, Ardalis.Result.Result<GetallAcademicSubSystemResponse>>
    {

        public async Task<Ardalis.Result.Result<GetallAcademicSubSystemResponse>> Handle(GetAllAcademicSystemsQuery request, CancellationToken cancellationToken)
        {
            var pagination = new PaginationResultDto();

            var items = _unitOfWork.Repository<Domain.Entities.Education.AcademicSystem>()
            .GetAll(
                x =>(!request.SchoolBranchId.HasValue || x.AcademicSystemSchools.Any(s => s.School.SchoolBranches.Any(x=>x.Id == request.SchoolBranchId)))&&
                    (string.IsNullOrEmpty(request.NameAr) && string.IsNullOrEmpty(request.NameEn)
                        || (!string.IsNullOrEmpty(request.NameAr) && x.NameAr.Contains(request.NameAr))
                        || (!string.IsNullOrEmpty(request.NameEn) && x.NameEn.Contains(request.NameEn))
                    ) &&
                    (string.IsNullOrEmpty(request.AcademicSubSystemName)
                        || x.AcademicsystemSubSystem.Any(s => s.AcademicSubSystem.NameEn.Contains(request.AcademicSubSystemName))
                        || x.AcademicsystemSubSystem.Any(s => s.AcademicSubSystem.NameAr.Contains(request.AcademicSubSystemName))
                    ) &&
                    (!request.CountryId.HasValue
                        || x.AcademicSystemCountry.Any(c => c.LKCountryId == request.CountryId.Value)
                    ) &&
                    (!request.SubsystemId.HasValue
                        || x.AcademicsystemSubSystem.Any(s => s.AcademicSubSystemId == request.SubsystemId)
                    ),
                request.PageIndex,
                request.PageSize,
                ref pagination,
                orderBy: x => x.Created,
                descending: true
            )
            .Select(academicSystem => new AcademicSubSystemResponse
            {
                Id = academicSystem.Id,
                NameAr = academicSystem.NameAr,
                NameEn = academicSystem.NameEn,
                Created= academicSystem.Created,
                GradeCount = academicSystem.AcademicsystemSubSystem
                .SelectMany(sub => sub.AcademicSubSystem.Grades)
                .Count(),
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
                return Ardalis.Result.Result.Error(_localizer["NOT_FOUND"]);


            var response = new GetallAcademicSubSystemResponse
            {
                AcademicSubSystemResponse = items,
                TotalItems = pagination.TotalItems,
                TotalPages = pagination.TotalPages,
                PageIndex = pagination.PageIndex,
                PageSize = pagination.PageSize
            };

            return Ardalis.Result.Result.Success(response, _localizer["RETRIEVED_SUCCESSFULLY"]);
        }
    }
}
