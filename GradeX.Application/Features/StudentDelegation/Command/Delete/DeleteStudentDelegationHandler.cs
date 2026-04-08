namespace GradeX.Application.Features.StudentDelegation.Command.Delete
{
    public class DeleteStudentDelegationHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer) : IRequestHandler<DeleteStudentDelegationCommand, ResponseResult<Guid>>
    {
        public async Task<ResponseResult<Guid>> Handle(DeleteStudentDelegationCommand request, CancellationToken cancellationToken)
        {
            var entity = _unitOfWork.Repository<Domain.Entities.Students.StudentDelegation>()
                      .GetAllAsTracking(x => x.Id == request.Id).FirstOrDefault();

            await _unitOfWork.Repository<Domain.Entities.Students.StudentDelegation>().DeleteAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();


            return ResponseResult<Guid>.Success(request.Id, _localizer["ADDED_SUCCESSFULY"]);
        }
    }
}
