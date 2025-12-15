
namespace GradeX.Application.Features.LKPaymentMethods.Commands.Update
{
    public class UpdateLKPaymentMethodCommand : IRequest<ResponseResult<LKPaymentMethodDto>>
    {
        public Guid Id { get; set; }

        public CreateLKPaymentMethodDto Dto { get; set; }

    }
}