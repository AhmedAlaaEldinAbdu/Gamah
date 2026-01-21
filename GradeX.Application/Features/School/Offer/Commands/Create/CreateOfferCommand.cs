
namespace GradeX.Application.Features.Offers.Commands.Create
{
    public class CreateOfferCommand : IRequest<ResponseResult<OfferDto>>
    {

        public CreateOfferDto Dto { get; set; }


    }
}


