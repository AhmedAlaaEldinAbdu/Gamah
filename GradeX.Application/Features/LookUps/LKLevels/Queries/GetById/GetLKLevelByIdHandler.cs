
namespace GradeX.Application.Features.LKLevels.Queries.GetById
{
    public class GetLKLevelByIdHandler(IUnitOfWork _unitOfWork)
        : IRequestHandler<GetLKLevelByIdQuery, ResponseResult<LKLevelsDto>>
    {
        public async Task<ResponseResult<LKLevelsDto>> Handle(GetLKLevelByIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var entity = await _unitOfWork.LKRepository<LKLevel>()
                            .GetAllAsTracking(x => x.Id == request.Id)
                            .Select(x => new LKLevelsDto
                            {
                                Id = x.Id,
                                NameEn = x.EnglishName,
                                NameAr = x.ArabicName
                            })
                            .FirstOrDefaultAsync(cancellationToken);


                if (entity == null)
                    return ResponseResult<LKLevelsDto>.Error("NOT_FOUND");


                return ResponseResult<LKLevelsDto>.Success(entity, "RETRIEVED_SUCCESSFULLY");
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }

}