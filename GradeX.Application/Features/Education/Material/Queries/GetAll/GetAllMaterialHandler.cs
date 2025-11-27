namespace GradeX.Application.Features.Materials.Queries.GetAll
{
    public class GetAllMaterialHandler(IUnitOfWork _unitOfWork) : IRequestHandler<GetAllMaterialsQuery, ResponseResult<GetAllMaterialDto>>
    {
        public async Task<ResponseResult<GetAllMaterialDto>> Handle(GetAllMaterialsQuery request, CancellationToken cancellationToken)
        {
            var pagination = new PaginationResultDto();

            var items = _unitOfWork.Repository<Material>()
                       .GetAll(
                where : m =>
                (string.IsNullOrEmpty(request.SearchName) || m.Name.Contains(request.SearchName) &&
                (!request.Level.HasValue || m.MaterialLevel == request.Level.Value)),
                pageNumber: request.PageIndex, pageSize: request.PageSize, ref pagination,
                orderBy: g => g.Created,
                descending: false)
                      .Select(x => new MaterialDto
                      {
                          Id = x.Id,
                          MaterialLevel = x.MaterialLevel,
                          Name= x.Name,
                          NameEn=x.NameEn,
                          SchoolStages = x.MaterialStages.Select(sc => new SchoolStagesDto
                          {
                              Id = sc.Id,
                              NameAr = sc.lKSchoolStage.ArabicName,
                              NameEn = sc.lKSchoolStage.EnglishName,
                          }).ToList(),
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