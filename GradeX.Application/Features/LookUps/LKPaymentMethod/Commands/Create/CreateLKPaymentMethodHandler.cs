using GradeX.Application.Features.LKPaymentMethods.Queries.GetById;

namespace GradeX.Application.Features.LKPaymentMethods.Commands.Create

{
    public class CreateLKPaymentMethodHandler(IUnitOfWork _unitOfWork, IMapper _mapper, IMediator _mediator
        , IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<CreateLKPaymentMethodCommand, ResponseResult<LKPaymentMethodDto>>
    {


        public async Task<ResponseResult<LKPaymentMethodDto>> Handle(CreateLKPaymentMethodCommand request, CancellationToken cancellationToken)
        {


            var entity = _mapper.Map<LKPaymentMethod>(request.Dto);


            await _unitOfWork.LKRepository<LKPaymentMethod>().AddAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            var dto = await _mediator.Send(new GetLKPaymentMethodByIdQuery { Id = entity.Id });

            return ResponseResult<LKPaymentMethodDto>.Success(dto.Data, _localizer["ADDED_SUCCESSFULY"]);
        }
    }

}
