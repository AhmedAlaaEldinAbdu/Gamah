
namespace GradeX.Application.Features.Materials.Queries.GetById
{
    public class GetAcademicSystemByIdQueryHandler(IUnitOfWork _unitOfWork) : IRequestHandler<GetMaterialByIdQuery, ResponseResult<MaterialDto>>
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
                                MaterialLevel = x.MaterialLevel,
                                SchoolStages = x.MaterialStages.Select(sc => new SchoolStagesDto
                                {
                                    Id = sc.Id,
                                    NameAr = sc.lKSchoolStage.ArabicName,
                                    NameEn = sc.lKSchoolStage.EnglishName,
                                }).ToList(),
                            })
                            .FirstOrDefaultAsync(cancellationToken);






                if (entity == null)
                    return ResponseResult<MaterialDto>.Error("NOT_FOUND");


                return ResponseResult<MaterialDto>.Success(entity, "RETRIEVED_SUCCESSFULLY");
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }

}