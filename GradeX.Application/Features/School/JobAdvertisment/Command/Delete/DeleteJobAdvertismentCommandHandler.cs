namespace GradeX.Application.Features.School.JobAdvertisment.Command.Delete
{
    public class DeleteJobAdvertismentCommandHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<DeleteJobAdvertismentCommand, ResponseResult<Guid>>
    {
        public async Task<ResponseResult<Guid>> Handle(DeleteJobAdvertismentCommand request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.Repository<JobAdvertisement>()
                .GetByIdAsync(request.Id);

            if (entity == null)
                return ResponseResult<Guid>.Error(_localizer["NOT_FOUND"]);

            await _unitOfWork.Repository<JobAdvertisement>().DeleteAsync(entity);

            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            return ResponseResult<Guid>.Success(request.Id, _localizer["DELETED_SUCCESSFULLY"]);
        }
    }
}