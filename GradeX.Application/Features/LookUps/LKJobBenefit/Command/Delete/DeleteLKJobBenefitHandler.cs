namespace GradeX.Application.Features.LKJobBenefit.Commands.Delete
{
    public class DeleteLKJobBenefitHandler(IUnitOfWork _unitOfWork)
        : IRequestHandler<DeleteLKJobBenefitCommand, ResponseResult<Guid>>
    {
        public async Task<ResponseResult<Guid>> Handle(DeleteLKJobBenefitCommand request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.LKRepository<Domain.Entities.LookUps.LKJobBenefit>().GetByIdAsync(request.Id);

            if (entity == null)
                return ResponseResult<Guid>.Error("NOT_FOUND");

            await _unitOfWork.LKRepository<Domain.Entities.LookUps.LKJobBenefit>().DeleteAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            return ResponseResult<Guid>.Success(request.Id, "DELETED_SUCCESSFULLY");
        }
    }

}
