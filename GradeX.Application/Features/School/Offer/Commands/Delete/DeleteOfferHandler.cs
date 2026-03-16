
namespace GradeX.Application.Features.Offers.Commands.Delete
{
    public class DeleteOfferHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<DeleteOfferCommand, ResponseResult<Guid>>
    {
        public async Task<ResponseResult<Guid>> Handle(DeleteOfferCommand request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.Repository<Offer>().GetByIdAsync(request.Id);

            if (entity == null)
                return ResponseResult<Guid>.Error(_localizer["NOT_FOUND"]);

            await _unitOfWork.Repository<Offer>().DeleteAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            return ResponseResult<Guid>.Success(request.Id, _localizer["DELETED_SUCCESSFULLY"]);
        }
    }

}
