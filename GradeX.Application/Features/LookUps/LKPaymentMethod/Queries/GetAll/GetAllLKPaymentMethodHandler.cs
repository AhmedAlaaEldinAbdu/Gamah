
namespace GradeX.Application.Features.LKPaymentMethods.Queries.GetAll
{
    public class GetAllLKPaymentMethodHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<GetAllLKPaymentMethodsQuery, ResponseResult<GetAllLKPaymentMethodDto>>
    {


        public async Task<ResponseResult<GetAllLKPaymentMethodDto>> Handle(GetAllLKPaymentMethodsQuery request, CancellationToken cancellationToken)
        {
            var pagination = new PaginationResultDto();

            var items = _unitOfWork.LKRepository<LKPaymentMethod>()
                       .GetAllAsTracking(request.PageIndex, request.PageSize, ref pagination)
                      .Select(x => new LKPaymentMethodDto
                      {
                          Id = x.Id,
                          ArabicName = x.ArabicName,
                          EnglishName = x.EnglishName,

                      })
                        .ToList();



            if (!items.Any())
                return ResponseResult<GetAllLKPaymentMethodDto>.Error(_localizer["NOT_FOUND"]);


            var response = new GetAllLKPaymentMethodDto
            {
                LKPaymentMethodDto = items,
                TotalItems = pagination.TotalItems,
                TotalPages = pagination.TotalPages,
                PageIndex = pagination.PageIndex,
                PageSize = pagination.PageSize
            };

            return ResponseResult<GetAllLKPaymentMethodDto>.Success(response, _localizer["RETRIEVED_SUCCESSFULLY"]);
        }
    }

}