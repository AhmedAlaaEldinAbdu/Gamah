
namespace GradeX.Application.Features.LKPaymentMethods.Commands.Create
{
    public class CreateLKPaymentMethodCommand : IRequest<ResponseResult<LKPaymentMethodDto>>
    {

        public CreateLKPaymentMethodDto Dto { get; set; }


    }
}


