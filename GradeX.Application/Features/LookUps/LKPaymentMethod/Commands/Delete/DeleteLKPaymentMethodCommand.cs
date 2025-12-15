

namespace GradeX.Application.Features.LKPaymentMethods.Commands.Delete
{
    public class DeleteLKPaymentMethodCommand : IRequest<ResponseResult<Guid>>
    {
        public Guid Id { get; set; }
    }
}