
namespace GradeX.Application.Features.StudentApplications.Commands.Delete
{
    public class DeleteStudentApplicationHandler(
        IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer) : IRequestHandler<DeleteStudentApplicationCommand, ResponseResult<Guid>>
    {


        public async Task<ResponseResult<Guid>> Handle(DeleteStudentApplicationCommand request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.Repository<Domain.Entities.Students.StudentApplication>()
                .GetAllAsTracking(x=> x.Id == request.Id)
                .FirstOrDefaultAsync();

            if (entity == null)
                return ResponseResult<Guid>.Error(_localizer["NOT_FOUND"]);

            if (entity.Status != StudentApplicationStatus.Pending)
                return ResponseResult<Guid>.Error(_localizer["ACTION_ALREADY_TAKEN"]);
            #region remove lists
            if (entity.StudentAspplicationPaidService.Any())
                await _unitOfWork.Repository<StudentApplicationPaidService>()
                        .DeleteRangeAsync(entity.StudentAspplicationPaidService);
            if (entity.StudentApplicationBooks.Any())
                await _unitOfWork.Repository<StudentApplicationBook>().DeleteRangeAsync(entity.StudentApplicationBooks);
            #endregion
            await _unitOfWork.Repository<StudentApplicationOffer>()
                  .DeleteRangeAsync(entity.StudentApplicationOffers);

            await _unitOfWork.Repository<Domain.Entities.Students.StudentApplication>().DeleteAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            return ResponseResult<Guid>.Success(request.Id, _localizer["DELETED_SUCCESSFULLY"]);
        }
    }

}
