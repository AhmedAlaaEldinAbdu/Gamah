
namespace GradeX.Application.Features.LKJobBenefit.Queries.GetAll
{
    public class GetAllLKJobBenefitHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<GetAllLKJobBenefitQuery, ResponseResult<GetAllLKJobBenefitDto>>
    {
        public async Task<ResponseResult<GetAllLKJobBenefitDto>> Handle(GetAllLKJobBenefitQuery request, CancellationToken cancellationToken)
        {
            var pagination = new PaginationResultDto();

            var items = _unitOfWork.LKRepository<Domain.Entities.LookUps.LKJobBenefit>()
                       .GetAllAsTracking(request.PageIndex, request.PageSize, ref pagination)
                      .Select(x => new LKJobBenefitDto
                      {
                          Id = x.Id,
                          NameAr = x.ArabicName,
                          NameEn = x.EnglishName
                      })
                        .ToList();

            if (!items.Any())
                return ResponseResult<GetAllLKJobBenefitDto>.Error(_localizer["NOT_FOUND"]);


            var response = new GetAllLKJobBenefitDto
            {
                LKJobBenefitDto = items,
                TotalItems = pagination.TotalItems,
                TotalPages = pagination.TotalPages,
                PageIndex = pagination.PageIndex,
                PageSize = pagination.PageSize
            };

            return ResponseResult<GetAllLKJobBenefitDto>.Success(response, _localizer["RETRIEVED_SUCCESSFULLY"]);
        }
    }

}