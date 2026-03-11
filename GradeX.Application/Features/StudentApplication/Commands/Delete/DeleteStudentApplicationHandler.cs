
namespace GradeX.Application.Features.StudentApplications.Commands.Delete
{
    public class DeleteStudentApplicationHandler(
        IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer) : IRequestHandler<DeleteStudentApplicationCommand, ResponseResult<Guid>>
    {


        public async Task<ResponseResult<Guid>> Handle(DeleteStudentApplicationCommand request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.Repository<Domain.Entities.Students.StudentApplication>().GetByIdAsync(request.Id);

            if (entity == null)
                return ResponseResult<Guid>.Error(_localizer["NOT_FOUND"]);
            await _unitOfWork.Repository<StudentApplicationPaidService>()
                        .DeleteRangeAsync(entity.StudentAspplicationPaidService);

            await _unitOfWork.Repository<StudentApplicationOffer>()
                  .DeleteRangeAsync(entity.StudentApplicationOffers);

            await _unitOfWork.Repository<Domain.Entities.Students.StudentApplication>().DeleteAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            return ResponseResult<Guid>.Success(request.Id, _localizer["DELETED_SUCCESSFULLY"]);
        }
    }

}
