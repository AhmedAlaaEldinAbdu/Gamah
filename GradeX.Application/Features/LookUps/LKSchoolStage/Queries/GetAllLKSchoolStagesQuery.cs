using GradeX.Application.Features.LookUps.LKSchoolStage.Dto;

namespace GradeX.Application.Features.LookUps.LKSchoolStage.Queries
{
    public class GetAllLKSchoolStagesQuery : IRequest<Ardalis.Result.Result<List<LKSchoolStageDto>>>
    {
        public LKSchoolStageDto dto { get; set; }
    }
    public class GetAllLKSchoolStagesQueryHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<GetAllLKSchoolStagesQuery, Ardalis.Result.Result<List<LKSchoolStageDto>>>
    {
        public async Task<Ardalis.Result.Result<List<LKSchoolStageDto>>> Handle(GetAllLKSchoolStagesQuery request, CancellationToken cancellationToken)
        {
            var lkSchoolStages = await _unitOfWork.LKRepository<Domain.Entities.LookUps.LKSchoolStage>()
                .GetAllNoTracking()
                .Select(ls => new LKSchoolStageDto
                {
                    Id = ls.Id,
                    NameAR = ls.ArabicName,
                    NameEN = ls.EnglishName
                })
                .ToListAsync(cancellationToken);
            return Ardalis.Result.Result.Success(lkSchoolStages, _localizer["RETRIEVED_SUCCESSFULLY"]);
        }
    }

}
