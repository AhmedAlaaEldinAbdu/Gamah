using GradeX.Application.Features.Education.Grade.Dtos;

namespace GradeX.Application.Features.Education.Grade.Queries.GetGradeBySubSystemId
{
    public class GetGradeBySubSystemIdQuery : IRequest<Ardalis.Result.Result<GetlAllGradeResponse>>
    {
        public Guid AcademicSubSystemId { get; set; }
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
    }

    public class GetGradeBySubSystemIdQueryHandler(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<GetGradeBySubSystemIdQuery, Ardalis.Result.Result<GetlAllGradeResponse>>
    {
        public async Task<Ardalis.Result.Result<GetlAllGradeResponse>> Handle(GetGradeBySubSystemIdQuery request, CancellationToken cancellationToken)
        {
            var paginationInfo = new PaginationResultDto();

            var grades =  unitOfWork.Repository<Domain.Entities.Education.Grade>()
                .GetAllAsTracking(x => x.AcademicSubSystemId == request.AcademicSubSystemId, request.PageIndex, request.PageSize, ref paginationInfo)
             .Select(x => new GetAllGradeDto
             {
                 Id = x.Id,
                 age = x.age,
                 NameAr = x.NameAr,
                 CreatedDate = x.Created,
                 NameEn = x.NameEn,
                 AcademicSubSystemGradeId = x.AcademicSubSystemId,
                 LKSchoolStageId = x.LKSchoolStageId,
                 LKSchoolStageNameAr = x.LKSchoolStage.ArabicName,
                 LKSchoolStageNameEn = x.LKSchoolStage.EnglishName,
                 AcademicSubSystemGradeDto = x.AcademicSubSystem == null
        ? null
        : new AcademicSubSystemGradeDto
        {
            Id = x.AcademicSubSystem.Id,
            NameAr = x.AcademicSubSystem.NameAr,
            NameEn = x.AcademicSubSystem.NameEn
        },

                 AcademicSystemsDto = x.AcademicSubSystem != null
        ? x.AcademicSubSystem.AcademicsystemSubSystems
            .Where(a => a.AcademicSystem != null)
            .Select(a => new AcademicSystemsGradeDto
            {
                Id = a.AcademicSystem.Id,
                NameAr = a.AcademicSystem.NameAr,
                NameEn = a.AcademicSystem.NameEn
            })
            .ToList()
        : new List<AcademicSystemsGradeDto>()
             })
.ToList();

            if (grades == null || !grades.Any())
                return Ardalis.Result.Result.Error(_localizer["NOT_FOUND"]);
            var response = new GetlAllGradeResponse
            {
                gradeDtos = grades,
                TotalItems = paginationInfo.TotalItems,
                TotalPages = paginationInfo.TotalPages,
                PageIndex = paginationInfo.PageIndex,
                PageSize = paginationInfo.PageSize
            };

            return Ardalis.Result.Result.Success(response, _localizer["RETRIEVED_SUCCESSFULY"]);
        }
    }
}
