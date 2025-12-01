
namespace GradeX.Application.Features.School.Offer.Command.Delete
{
    public class DeleteOfferCommand : IRequest<ResponseResult<Guid>>
    {
        public Guid Id { get; set; }

        public DeleteOfferCommand(Guid id)
        {
            Id = id;
        }
    }
}
