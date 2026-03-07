
namespace GradeX.Application.Features.LKTeacherLevels.Queries.GetAll
{
    public class GetAllLKTeacherLevelHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer) : IRequestHandler<GetAllLKTeacherLevelsQuery, ResponseResult<GetAllLKTeacherLevelDto>>
    {


        public async Task<ResponseResult<GetAllLKTeacherLevelDto>> Handle(GetAllLKTeacherLevelsQuery request, CancellationToken cancellationToken)
        {
            var pagination = new PaginationResultDto();

            var items = _unitOfWork.LKRepository<LKTeacherLevel>()
                       .GetAllAsTracking(request.PageIndex, request.PageSize, ref pagination)
                      .Select(x => new LKTeacherLevelDto
                      {
                          Id = x.Id,
                          ArabicName= x.ArabicName,
                          EnglishName= x.EnglishName,

                      })
                        .ToList();



            if (!items.Any())
                return ResponseResult<GetAllLKTeacherLevelDto>.Error(_localizer["NOT_FOUND"]);


            var response = new GetAllLKTeacherLevelDto
            {
                LKTeacherLevelDto = items,
                TotalItems = pagination.TotalItems,
                TotalPages = pagination.TotalPages,
                PageIndex = pagination.PageIndex,
                PageSize = pagination.PageSize
            };

            return ResponseResult<GetAllLKTeacherLevelDto>.Success(response, _localizer["RETRIEVED_SUCCESSFULLY"]);
        }
    }

}