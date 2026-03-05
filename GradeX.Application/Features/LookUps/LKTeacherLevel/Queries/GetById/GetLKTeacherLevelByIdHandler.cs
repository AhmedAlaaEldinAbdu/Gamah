
namespace GradeX.Application.Features.LKTeacherLevels.Queries.GetById
{
    public class GetLKTeacherLevelByIdHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer) : IRequestHandler<GetLKTeacherLevelByIdQuery, ResponseResult<LKTeacherLevelDto>>
    {


        public async Task<ResponseResult<LKTeacherLevelDto>> Handle(GetLKTeacherLevelByIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var entity = await _unitOfWork.LKRepository<LKTeacherLevel>()
                            .GetAllAsTracking(x => x.Id == request.Id)
                            .Select(x => new LKTeacherLevelDto
                            {
                                Id = x.Id,
                                ArabicName = x.ArabicName,
                                EnglishName = x.EnglishName,

                            })
                            .FirstOrDefaultAsync(cancellationToken);






                if (entity == null)
                    return ResponseResult<LKTeacherLevelDto>.Error(_localizer["NOT_FOUND"]);


                return ResponseResult<LKTeacherLevelDto>.Success(entity, _localizer["RETRIEVED_SUCCESSFULLY"]);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }

}