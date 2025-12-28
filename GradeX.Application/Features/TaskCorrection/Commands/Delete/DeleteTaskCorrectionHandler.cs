
namespace GradeX.Application.Features.TaskCorrections.Commands.Delete
{
    public class DeleteTaskCorrectionHandler(IUnitOfWork _unitOfWork) : IRequestHandler<DeleteTaskCorrectionCommand, ResponseResult<Guid>>
    {


        public async Task<ResponseResult<Guid>> Handle(DeleteTaskCorrectionCommand request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.Repository<TaskCorrection>().GetByIdAsync(request.Id);

            if (entity == null)
                return ResponseResult<Guid>.Error("NOT_FOUND");
            var taskStudent = await _unitOfWork.Repository<TaskStudent>().GetByIdAsync(entity.TaskStudentId);
            taskStudent.SubmissionStatus = SubmissionStatus.CorrectionPending;
            await _unitOfWork.Repository<TaskStudent>().UpdateAsync(taskStudent);

            await _unitOfWork.Repository<TaskCorrection>().DeleteAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            return ResponseResult<Guid>.Success(request.Id, "DELETED_SUCCESSFULLY");
        }
    }

}
