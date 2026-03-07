using GradeX.Application.Features.LookUps.Language.Dtos;

namespace GradeX.Application.Features.LookUps.Language.Queries.GetById
{
    public class GetLanguageByIdQueryHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer) :
        IRequestHandler<GetLanguageByIdQuery, ResponseResult<LanguageDto>>
    {
        public async Task<ResponseResult<LanguageDto>> Handle(GetLanguageByIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var entity = await _unitOfWork.LKRepository<Domain.Entities.LookUps.LKLanguage>()
                            .GetAllAsTracking(x => x.Id == request.Id)
                            .Select(x => new LanguageDto
                            {
                                Id = x.Id,
                                ArabicName = x.ArabicName,
                                EnglishName = x.EnglishName
                            })
                            .FirstOrDefaultAsync(cancellationToken);

                if (entity == null)
                    return ResponseResult<LanguageDto>.Error(_localizer["NOT_FOUND"]);


                return ResponseResult<LanguageDto>.Success(entity, _localizer["RETRIEVED_SUCCESSFULLY"]);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
