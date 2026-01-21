
namespace GradeX.Application.Features.LKAdministrativePositions.Queries.GetAll
{
    public class GetAllLKAdministrativePositionHandler(IUnitOfWork _unitOfWork) : IRequestHandler<GetAllLKAdministrativePositionsQuery, ResponseResult<GetAllLKAdministrativePositionDto>>
    {


        public async Task<ResponseResult<GetAllLKAdministrativePositionDto>> Handle(GetAllLKAdministrativePositionsQuery request, CancellationToken cancellationToken)
        {
            var pagination = new PaginationResultDto();

            var items = _unitOfWork.LKRepository<LKAdministrativePosition>()
                       .GetAllAsTracking(request.PageIndex, request.PageSize, ref pagination)
                      .Select(x => new LKAdministrativePositionDto
                      {
                          Id = x.Id,
                          ArabicName = x.ArabicName,
                          EnglishName = x.EnglishName,

                      })
                        .ToList();



            if (!items.Any())
                return ResponseResult<GetAllLKAdministrativePositionDto>.Error("NOT_FOUND");


            var response = new GetAllLKAdministrativePositionDto
            {
                LKAdministrativePositionDto = items,
                TotalItems = pagination.TotalItems,
                TotalPages = pagination.TotalPages,
                PageIndex = pagination.PageIndex,
                PageSize = pagination.PageSize
            };

            return ResponseResult<GetAllLKAdministrativePositionDto>.Success(response, "RETRIEVED_SUCCESSFULLY");
        }
    }

}