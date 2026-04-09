using GradeX.Application.Features.Customers.Queries.GetById;

namespace GradeX.Application.Features.Customers.Commands.Update
{
    public class UpdateCustomerHandler(IUnitOfWork _unitOfWork, IMapper _mapper, IMediator _mediator, IStringLocalizer<SharedResource> _localizer) : IRequestHandler<UpdateCustomerCommand, ResponseResult<CustomerDto>>
    {


        public async Task<ResponseResult<CustomerDto>> Handle(UpdateCustomerCommand request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.Repository<Customer>().GetByIdAsync(request.Id);

            if (entity == null)
                return ResponseResult<CustomerDto>.Error(_localizer["NOT_FOUND"]);

            _mapper.Map(request.Dto, entity);


            await _unitOfWork.Repository<Customer>().UpdateAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            var dto = await _mediator.Send(new GetCustomerByIdQuery { Id = entity.Id });

            return ResponseResult<CustomerDto>.Success(dto.Data, _localizer["UPDATED_SUCCESSFULLY"]);

        }
    }

}