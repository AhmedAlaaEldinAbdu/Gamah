
namespace GradeX.Application.Features.LKPaymentMethods.Queries.GetAll
{
    public class GetAllLKPaymentMethodsQuery : IRequest<ResponseResult<GetAllLKPaymentMethodDto>>
    {
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 10;


    }
}