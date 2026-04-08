
namespace GradeX.Application.Features.Regions.Commands.Delete
{
    public class DeleteRegionHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer) : IRequestHandler<DeleteRegionCommand, Ardalis.Result.Result<Guid>>
    {


        public async Task<Ardalis.Result.Result<Guid>> Handle(DeleteRegionCommand request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.LKRepository<Region>().GetByIdAsync(request.Id);

            if (entity == null)
                return Ardalis.Result.Result.Error("NOT_FOUND");

            await _unitOfWork.LKRepository<Region>().DeleteAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            return Ardalis.Result.Result.Success(request.Id, _localizer["DELETED_SUCCESSFULLY"]);
        }
    }

}
