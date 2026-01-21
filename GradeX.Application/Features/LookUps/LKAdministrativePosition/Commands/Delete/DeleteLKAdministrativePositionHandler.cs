
namespace GradeX.Application.Features.LKAdministrativePositions.Commands.Delete
{
    public class DeleteLKAdministrativePositionHandler(IUnitOfWork _unitOfWork) : IRequestHandler<DeleteLKAdministrativePositionCommand, ResponseResult<Guid>>
    {


        public async Task<ResponseResult<Guid>> Handle(DeleteLKAdministrativePositionCommand request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.LKRepository<LKAdministrativePosition>().GetByIdAsync(request.Id);

            if (entity == null)
                return ResponseResult<Guid>.Error("NOT_FOUND");

            await _unitOfWork.LKRepository<LKAdministrativePosition>().DeleteAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            return ResponseResult<Guid>.Success(request.Id, "DELETED_SUCCESSFULLY");
        }
    }

}
