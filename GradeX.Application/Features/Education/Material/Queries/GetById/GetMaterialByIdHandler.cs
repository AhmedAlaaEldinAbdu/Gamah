namespace GradeX.Application.Features.Materials.Queries.GetById
{
    public class GetAcademicSystemByIdQueryHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<GetMaterialByIdQuery, ResponseResult<MaterialDto>>
    {
        public async Task<ResponseResult<MaterialDto>> Handle(GetMaterialByIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var entity = await _unitOfWork.Repository<Material>()
                            .GetAllAsTracking(x => x.Id == request.Id)
                            .Select(x => new MaterialDto
                            {
                                Id = x.Id,
                                Name = x.Name,
                                NameEn = x.NameEn,
                                SchoolBranchesId=x.SchoolBranchesId,
                                MaterialLevel = x.MaterialLevel,
                                SchoolGrades = x.MaterialGrades.Select(sc => new SchoolGradesDto
                                {
                                    Id = sc.Id,
                                    GradeId = sc.GradeId, 
                                    NameAr = sc.Grade.NameAr,
                                    NameEn = sc.Grade.NameEn,
                                }).ToList(),
                            })
                            .FirstOrDefaultAsync(cancellationToken);

                if (entity == null)
                    return ResponseResult<MaterialDto>.Error(_localizer["NOT_FOUND"]);


                return ResponseResult<MaterialDto>.Success(entity, _localizer["RETRIEVED_SUCCESSFULLY"]);
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}