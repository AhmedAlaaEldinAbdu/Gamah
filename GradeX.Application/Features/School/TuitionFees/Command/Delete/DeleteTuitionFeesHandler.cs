namespace GradeX.Application.Features.School.TuitionFees.Command.Delete
{
    public class DeleteTuitionFeesHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<DeleteTuitionFeesCommand, ResponseResult<Guid>>
    {
        public async Task<ResponseResult<Guid>> Handle(DeleteTuitionFeesCommand request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.Repository<Domain.Entities.School.TuitionFees>().GetByIdAsync(request.Id);

            if (entity == null)
                return ResponseResult<Guid>.Error(_localizer["NOT_FOUND"]);

            await _unitOfWork.Repository<Domain.Entities.School.TuitionFees>().DeleteAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            return ResponseResult<Guid>.Success(request.Id, _localizer["DELETED_SUCCESSFULLY"]);
        }
    }
}
