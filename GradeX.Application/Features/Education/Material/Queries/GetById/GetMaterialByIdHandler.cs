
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