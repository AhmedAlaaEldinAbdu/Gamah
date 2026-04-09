using GradeX.Application.Features.Customers.Queries.GetById;
using GradeX.Domain.Entities.Customers;

namespace GradeX.Application.Features.Customers.Commands.Create

{
    public class CreateCustomerHandler(IUnitOfWork _unitOfWork, IMapper _mapper, IMediator _mediator, IStringLocalizer<SharedResource> _localizer) : IRequestHandler<CreateCustomerCommand, ResponseResult<CustomerDto>>
    {


        public async Task<ResponseResult<CustomerDto>> Handle(CreateCustomerCommand request, CancellationToken cancellationToken)
        {


            var entity = _mapper.Map<Customer>(request.Dto);


            await _unitOfWork.Repository<Customer>().AddAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            var dto = await _mediator.Send(new GetCustomerByIdQuery { Id = entity.Id });

            return ResponseResult<CustomerDto>.Success(dto.Data, _localizer["ADDED_SUCCESSFULY"]);
        }
    }

}
