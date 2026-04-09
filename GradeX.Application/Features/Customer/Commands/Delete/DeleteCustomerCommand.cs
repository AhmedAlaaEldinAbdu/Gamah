

namespace GradeX.Application.Features.Customers.Commands.Delete
{
    public class DeleteCustomerCommand : IRequest<ResponseResult<Guid>>
    {
        public Guid Id { get; set; }
    }
}