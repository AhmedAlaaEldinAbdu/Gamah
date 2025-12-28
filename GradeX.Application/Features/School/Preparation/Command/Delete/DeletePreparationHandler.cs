


namespace GradeX.Application.Features.School.Preparation.Command.Delete
{
    public class DeletePreparationHandler(IUnitOfWork _unitOfWork) : IRequestHandler<DeletePreparationCommand, ResponseResult<Guid>>
    {
        public async Task<ResponseResult<Guid>> Handle(DeletePreparationCommand request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.Repository<Domain.Entities.School.Preparation>().GetByIdAsync(request.Id);

            if (entity == null)
                return ResponseResult<Guid>.Error("NOT_FOUND");

            await _unitOfWork.Repository<Domain.Entities.School.Preparation>().DeleteAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            return ResponseResult<Guid>.Success(request.Id, "DELETED_SUCCESSFULLY");
        }
    }
}
