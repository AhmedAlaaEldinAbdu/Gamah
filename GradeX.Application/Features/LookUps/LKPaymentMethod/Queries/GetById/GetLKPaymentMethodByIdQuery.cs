
namespace GradeX.Application.Features.LKPaymentMethods.Queries.GetById
{
    public class GetLKPaymentMethodByIdQuery : IRequest<ResponseResult<LKPaymentMethodDto>>
    {
        public Guid Id { get; set; }
    }
}