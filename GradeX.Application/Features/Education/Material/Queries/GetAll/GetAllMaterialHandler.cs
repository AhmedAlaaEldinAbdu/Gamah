namespace GradeX.Application.Features.Materials.Queries.GetAll
{
    public class GetAllMaterialHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<GetAllMaterialsQuery, ResponseResult<GetAllMaterialDto>>
    {
        public async Task<ResponseResult<GetAllMaterialDto>> Handle(GetAllMaterialsQuery request, CancellationToken cancellationToken)
        {
            var pagination = new PaginationResultDto();

            var items = _unitOfWork.Repository<Material>()
                       .GetAll(
                where : m =>
                ( m.SchoolBranchesId == request.SchoolBranchId)&&
                (string.IsNullOrEmpty(request.SearchName) || m.Name.Contains(request.SearchName)) &&
                (!request.Level.HasValue || m.MaterialLevel == request.Level.Value) &&
                (!request.GradeId.HasValue || m.MaterialGrades.Any(g => g.GradeId == request.GradeId.Value)),
                pageNumber: request.PageIndex, pageSize: request.PageSize, ref pagination,
                orderBy: g => g.Created,
                descending: false)
                      .Select(x => new MaterialDto
                      {
                          Id = x.Id,
                          MaterialLevel = x.MaterialLevel,
                          Name= x.Name,
                          NameEn=x.NameEn,
                          SchoolGrades = x.MaterialGrades.Select(sc => new SchoolGradesDto
                          {
                              Id = sc.Id,
                              GradeId=sc.GradeId,
                              NameAr = sc.Grade.NameAr,
                              NameEn = sc.Grade.NameEn,
                          }).ToList(),
                      })
                        .ToList();

            if (!items.Any())
                return ResponseResult<GetAllMaterialDto>.Error(_localizer["NOT_FOUND"]);


            var response = new GetAllMaterialDto
            {
                MaterialDto = items,
                TotalItems = pagination.TotalItems,
                TotalPages = pagination.TotalPages,
                PageIndex = pagination.PageIndex,
                PageSize = pagination.PageSize
            };

            return ResponseResult<GetAllMaterialDto>.Success(response, _localizer["RETRIEVED_SUCCESSFULLY"]);
        }
    }

}