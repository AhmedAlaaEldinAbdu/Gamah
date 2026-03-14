
namespace GradeX.Application.Features.StudentInterviews.Commands.Delete
{
    public class DeleteStudentInterviewHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer) : IRequestHandler<DeleteStudentInterviewCommand, ResponseResult<Guid>>
    {


        public async Task<ResponseResult<Guid>> Handle(DeleteStudentInterviewCommand request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.Repository<StudentInterview>().GetByIdAsync(request.Id);

            if (entity == null)
                return ResponseResult<Guid>.Error(_localizer["NOT_FOUND"]);

            await _unitOfWork.Repository<StudentInterview>().DeleteAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            return ResponseResult<Guid>.Success(request.Id, _localizer["DELETED_SUCCESSFULLY"]);
        }
    }

}
