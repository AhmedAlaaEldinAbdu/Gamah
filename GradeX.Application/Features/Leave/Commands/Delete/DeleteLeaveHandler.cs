
namespace GradeX.Application.Features.Leaves.Commands.Delete
{
    public class DeleteLeaveHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<DeleteLeaveCommand, Ardalis.Result.Result<Guid>>
    {


        public async Task<Ardalis.Result.Result<Guid>> Handle(DeleteLeaveCommand request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.Repository<Leave>().GetByIdAsync(request.Id);

            if (entity == null)
                return Ardalis.Result.Result.Error(_localizer["NOT_FOUND"]);

            await _unitOfWork.Repository<Leave>().DeleteAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            return Ardalis.Result.Result.Success(request.Id, _localizer["DELETED_SUCCESSFULLY"]);
        }
    }

}
