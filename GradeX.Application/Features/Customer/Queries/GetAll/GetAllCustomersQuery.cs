
namespace GradeX.Application.Features.Customers.Queries.GetAll
{
    public class GetAllCustomersQuery : IRequest<ResponseResult<GetAllCustomerDto>>
    {
        public string? Search {  get; set; }
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 10;


    }
}