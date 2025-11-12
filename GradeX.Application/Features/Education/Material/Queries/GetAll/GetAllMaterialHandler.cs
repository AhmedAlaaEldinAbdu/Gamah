
namespace GradeX.Application.Features.Materials.Queries.GetAll
{
    public class GetAllMaterialHandler(IUnitOfWork _unitOfWork) : IRequestHandler<GetAllMaterialsQuery, ResponseResult<GetAllMaterialDto>>
    {


        public async Task<ResponseResult<GetAllMaterialDto>> Handle(GetAllMaterialsQuery request, CancellationToken cancellationToken)
        {
            var pagination = new PaginationResultDto();

            var items = _unitOfWork.Repository<Material>()
                       .GetAllAsTracking(request.PageIndex, request.PageSize, ref pagination)
                      .Select(x => new MaterialDto
                      {
                          Id = x.Id,

                      })
                        .ToList();



            if (!items.Any())
                return ResponseResult<GetAllMaterialDto>.Error("NOT_FOUND");


            var response = new GetAllMaterialDto
            {
                MaterialDto = items,
                TotalItems = pagination.TotalItems,
                TotalPages = pagination.TotalPages,
                PageIndex = pagination.PageIndex,
                PageSize = pagination.PageSize
            };

            return ResponseResult<GetAllMaterialDto>.Success(response, "RETRIEVED_SUCCESSFULLY");
        }
    }

}