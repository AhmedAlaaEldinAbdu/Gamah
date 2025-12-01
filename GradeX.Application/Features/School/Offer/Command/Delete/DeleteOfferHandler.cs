


namespace GradeX.Application.Features.School.Offer.Command.Delete
{
    public class DeleteOfferHandler(IUnitOfWork _unitOfWork) : IRequestHandler<DeleteOfferCommand, ResponseResult<Guid>>
    {
        public async Task<ResponseResult<Guid>> Handle(DeleteOfferCommand request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.Repository<Domain.Entities.School.Offer>().GetByIdAsync(request.Id);

            if (entity == null)
                return ResponseResult<Guid>.Error("NOT_FOUND");

            entity.IsDeleted = true;

            await _unitOfWork.Repository<Domain.Entities.School.Offer>().UpdateAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            return ResponseResult<Guid>.Success(request.Id, "DELETED_SUCCESSFULLY");
        }
    }
}
