
namespace GradeX.Application.Features.LKAdministrativePositions.Queries.GetById
{
    public class GetLKAdministrativePositionByIdHandler(IUnitOfWork _unitOfWork) : IRequestHandler<GetLKAdministrativePositionByIdQuery, ResponseResult<LKAdministrativePositionDto>>
    {


        public async Task<ResponseResult<LKAdministrativePositionDto>> Handle(GetLKAdministrativePositionByIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var entity = await _unitOfWork.LKRepository<LKAdministrativePosition>()
                            .GetAllAsTracking(x => x.Id == request.Id)
                            .Select(x => new LKAdministrativePositionDto
                            {
                                Id = x.Id,
                                ArabicName = x.ArabicName,
                                EnglishName = x.EnglishName,
                            })
                            .FirstOrDefaultAsync(cancellationToken);






                if (entity == null)
                    return ResponseResult<LKAdministrativePositionDto>.Error("NOT_FOUND");


                return ResponseResult<LKAdministrativePositionDto>.Success(entity, "RETRIEVED_SUCCESSFULLY");
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }

}