using GradeX.Application.Features.Education.AcademicSubSystem.Dtos;
using GradeX.Infrastructure.Repostories;

namespace GradeX.Application.Features.Education.AcademicSubSystem.Queries.GetAllAcademicSubSystems
{
    public class GetAllAcademicSubSystemsQuery : IRequest<Ardalis.Result.Result<GetAllAcademicSubSystemResponse>>
    {
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }

    public class GetAllAcademicSubSystemsQueryHandler : IRequestHandler<GetAllAcademicSubSystemsQuery, Ardalis.Result.Result<GetAllAcademicSubSystemResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetAllAcademicSubSystemsQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Ardalis.Result.Result<GetAllAcademicSubSystemResponse>> Handle(GetAllAcademicSubSystemsQuery request, CancellationToken cancellationToken)
        {
            var pagination = new PaginationResultDto();

            var items = _unitOfWork.Repository<Domain.Entities.Education.AcademicSubSystem>()
                .GetAllAsNoTracking(request.PageIndex, request.PageSize, ref pagination)
                .Select(x => new AcademicSubSystemDto
                {
                    Id = x.Id,
                    NameAr = x.NameAr,
                    NameEn = x.NameEn
                }).ToList();


            if (!items.Any())
                return Ardalis.Result.Result.Error("NOT_FOUND");


            var response = new GetAllAcademicSubSystemResponse
            {
                AcademicSubSystemDto = items,
                TotalItems = pagination.TotalItems,
                TotalPages = pagination.TotalPages,
                PageIndex = pagination.PageIndex,
                PageSize = pagination.PageSize
            };

            return Ardalis.Result.Result.Success(response, "RETRIEVED_SUCCESSFULLY");
        }
    }
}
