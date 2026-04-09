
namespace GradeX.Application.Features.Customers.Commands.Create
{
    public class CreateCustomerCommand : IRequest<ResponseResult<CustomerDto>>
    {

        public CreateCustomerDto Dto { get; set; }


    }
}


