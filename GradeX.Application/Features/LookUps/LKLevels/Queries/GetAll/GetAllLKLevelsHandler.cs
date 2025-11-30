
namespace GradeX.Application.Features.LKLevels.Queries.GetAll
{
    public class GetAllLKLevelsHandler(IUnitOfWork _unitOfWork)
        : IRequestHandler<GetAllLKLevelsQuery, ResponseResult<GetAllLKLevelsDto>>
    {
        public async Task<ResponseResult<GetAllLKLevelsDto>> Handle(GetAllLKLevelsQuery request, CancellationToken cancellationToken)
        {
            var pagination = new PaginationResultDto();

            var items = _unitOfWork.LKRepository<LKLevel>()
                       .GetAllAsTracking(request.PageIndex, request.PageSize, ref pagination)
                      .Select(x => new LKLevelsDto
                      {
                          Id = x.Id,
                          NameAr = x.ArabicName,
                          NameEn = x.EnglishName
                      })
                        .ToList();

            if (!items.Any())
                return ResponseResult<GetAllLKLevelsDto>.Error("NOT_FOUND");


            var response = new GetAllLKLevelsDto
            {
                LKLevelsDto = items,
                TotalItems = pagination.TotalItems,
                TotalPages = pagination.TotalPages,
                PageIndex = pagination.PageIndex,
                PageSize = pagination.PageSize
            };

            return ResponseResult<GetAllLKLevelsDto>.Success(response, "RETRIEVED_SUCCESSFULLY");
        }
    }

}