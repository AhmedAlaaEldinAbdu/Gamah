using GradeX.Application.Features.LKPaymentMethods.Queries.GetById;

namespace GradeX.Application.Features.LKPaymentMethods.Commands.Update
{
    public class UpdateLKPaymentMethodHandler(IUnitOfWork _unitOfWork, IMapper _mapper, IMediator _mediator
        , IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<UpdateLKPaymentMethodCommand, ResponseResult<LKPaymentMethodDto>>
    {


        public async Task<ResponseResult<LKPaymentMethodDto>> Handle(UpdateLKPaymentMethodCommand request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.LKRepository<LKPaymentMethod>().GetByIdAsync(request.Id);

            if (entity == null)
                return ResponseResult<LKPaymentMethodDto>.Error(_localizer["NOT_FOUND"]);

            _mapper.Map(request.Dto, entity);


            await _unitOfWork.LKRepository<LKPaymentMethod>().UpdateAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            var dto = await _mediator.Send(new GetLKPaymentMethodByIdQuery { Id = entity.Id });

            return ResponseResult<LKPaymentMethodDto>.Success(dto.Data, _localizer["UPDATED_SUCCESSFULLY"]);

        }
    }

}