
using GradeX.Application.Common.Response.Exceptions;

namespace GradeX.Application.Features.TaskCorrections.Commands.Delete
{
    public class DeleteTaskCorrectionTeacherHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer) : IRequestHandler<DeleteTaskCorrectionTeacherCommand, TeacherResponseResult<Guid>>
    {


        public async Task<TeacherResponseResult<Guid>> Handle(DeleteTaskCorrectionTeacherCommand request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.Repository<TaskCorrection>().GetByIdAsync(request.Id);

            if (entity == null)
                throw new NotFoundException(_localizer["NOT_FOUND"]);
            var taskStudent = await _unitOfWork.Repository<TaskStudent>().GetByIdAsync(entity.TaskStudentId);
            taskStudent.SubmissionStatus = SubmissionStatus.CorrectionPending;
            await _unitOfWork.Repository<TaskStudent>().UpdateAsync(taskStudent);

            await _unitOfWork.Repository<TaskCorrection>().DeleteAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            return TeacherResponseResult<Guid>.Success(request.Id, "DELETED_SUCCESSFULLY");
        }
    }

}
