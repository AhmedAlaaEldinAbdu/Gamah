
namespace GradeX.Application.Features.Customers.Commands.Update
{
    public class UpdateCustomerCommand : IRequest<ResponseResult<CustomerDto>>
    {
        public Guid Id { get; set; }

        public CreateCustomerDto Dto { get; set; }

    }
}