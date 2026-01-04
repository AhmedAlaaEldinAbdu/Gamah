
namespace GradeX.Application.Features.Offers.Commands.Update
{
    public class UpdateOfferCommand : IRequest<ResponseResult<OfferDto>>
    {
        public Guid Id { get; set; }

        public CreateOfferDto Dto { get; set; }

    }
}