

using GradeX.Application.Features.School.Offer.Dtos;

namespace GradeX.Application.Features.School.Offer.Command.Create
{
    public class CreateOfferCommand : IRequest<ResponseResult<CreateOfferResponse>>
    {
        public CreateOfferCommand(Guid schoolBrancheId, List<CreateOfferRequest> request)
        {
            SchoolBrancheId = schoolBrancheId;
            Request = request;
        }

        public Guid SchoolBrancheId { get; set; }
        public List<CreateOfferRequest> Request { get; set; }
    }
}
