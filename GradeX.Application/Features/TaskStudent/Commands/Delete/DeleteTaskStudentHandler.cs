
namespace GradeX.Application.Features.TaskStudents.Commands.Delete
{
    public class DeleteTaskStudentHandler(IUnitOfWork _unitOfWork) : IRequestHandler<DeleteTaskStudentCommand, ResponseResult<Guid>>
    {


        public async Task<ResponseResult<Guid>> Handle(DeleteTaskStudentCommand request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.Repository<TaskStudent>().GetByIdAsync(request.Id);

            if (entity == null)
                return ResponseResult<Guid>.Error("NOT_FOUND");
            entity.Attachments.Clear();
            entity.SubmissionStatus = SubmissionStatus.NotSubmitted;




            await _unitOfWork.Repository<TaskStudent>().UpdateAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            return ResponseResult<Guid>.Success(request.Id, "DELETED_SUCCESSFULLY");
        }
    }

}
