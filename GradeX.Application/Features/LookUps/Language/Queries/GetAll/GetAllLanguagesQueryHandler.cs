using GradeX.Application.Features.LookUps.Language.Dtos;

namespace GradeX.Application.Features.LookUps.Language.Queries.GetAll
{
    public class GetAllLanguagesQueryHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer) :
        IRequestHandler<GetAllLanguagesQuery, ResponseResult<GetAllLanguagesDto>>
    {
        public async Task<ResponseResult<GetAllLanguagesDto>> Handle(GetAllLanguagesQuery request, CancellationToken cancellationToken)
        {
            var pagination = new PaginationResultDto();

            var items = _unitOfWork.LKRepository<Domain.Entities.LookUps.LKLanguage>()
                       .GetAllAsTracking(request.PageIndex, request.PageSize, ref pagination)
                      .Select(x => new LanguageDto
                      {
                          Id = x.Id,
                          ArabicName = x.ArabicName ?? "",
                          EnglishName = x.EnglishName ?? ""
                      })
                        .ToList();

            if (!items.Any())
                return ResponseResult<GetAllLanguagesDto>.Error(_localizer["NOT_FOUND"]);


            var response = new GetAllLanguagesDto
            {
                LanguageDto = items,
                TotalItems = pagination.TotalItems,
                TotalPages = pagination.TotalPages,
                PageIndex = pagination.PageIndex,
                PageSize = pagination.PageSize
            };

            return ResponseResult<GetAllLanguagesDto>.Success(response, _localizer["RETRIEVED_SUCCESSFULLY"]);
        }
    }
}
