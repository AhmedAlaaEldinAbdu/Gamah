

using GradeX.Application.Features.School.Offer.Dtos;

namespace GradeX.Application.Features.School.Offer.Command.Update
{
    public class UpdateOfferCommand : IRequest<ResponseResult<OfferDto>>
    {
        public UpdateOfferCommand(Guid id, UpdateOfferRequest request)
        {
            Id = id;
            Request = request;
        }

        public Guid Id { get; set; }
        public UpdateOfferRequest Request { get; set; }
    }
}
