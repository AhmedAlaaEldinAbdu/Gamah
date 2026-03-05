
namespace GradeX.Application.Features.LKPaymentMethods.Queries.GetById
{
    public class GetLKPaymentMethodByIdHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<GetLKPaymentMethodByIdQuery, ResponseResult<LKPaymentMethodDto>>
    {


        public async Task<ResponseResult<LKPaymentMethodDto>> Handle(GetLKPaymentMethodByIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var entity = await _unitOfWork.LKRepository<LKPaymentMethod>()
                            .GetAllAsTracking(x => x.Id == request.Id)
                            .Select(x => new LKPaymentMethodDto
                            {
                                Id = x.Id,
                                ArabicName = x.ArabicName,
                                EnglishName = x.EnglishName,

                            })
                            .FirstOrDefaultAsync(cancellationToken);






                if (entity == null)
                    return ResponseResult<LKPaymentMethodDto>.Error(_localizer["NOT_FOUND"]);


                return ResponseResult<LKPaymentMethodDto>.Success(entity, _localizer["RETRIEVED_SUCCESSFULLY"]);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }

}