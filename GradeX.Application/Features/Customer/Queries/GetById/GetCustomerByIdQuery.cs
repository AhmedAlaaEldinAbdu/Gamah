
namespace GradeX.Application.Features.Customers.Queries.GetById
{
    public class GetCustomerByIdQuery : IRequest<ResponseResult<CustomerDto>>
    {
        public Guid Id { get; set; }
    }
}