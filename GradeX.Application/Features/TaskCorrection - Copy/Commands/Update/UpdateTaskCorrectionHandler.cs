using GradeX.Application.Common.Response.Exceptions;
using GradeX.Application.Features.TaskCorrections.Queries.GetById;

namespace GradeX.Application.Features.TaskCorrections.Commands.Update
{
    public class UpdateTaskCorrectionTeacherHandler(
        IUploadService _uploadService, IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer, IMediator _mediator)
        : IRequestHandler<UpdateTaskCorrectionTeacherCommand, TeacherResponseResult<TaskCorrectionDto>>
    {
        public async Task<TeacherResponseResult<TaskCorrectionDto>> Handle(UpdateTaskCorrectionTeacherCommand request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.Repository<TaskCorrection>().GetByIdAsync(request.Id);

            if (entity == null)
                throw new NotFoundException(_localizer["NOT_FOUND"]);

            entity.TaskStudentId = request.TaskStudentId;
            entity.StudentScore = request.StudentScore;
            entity.MaxScore = request.MaxScore;
            entity.CorrectionType = request.CorrectionType;
            entity.Feedback = request.Feedback;
            entity.EvaluationGrade = request.EvaluationGrade;

            entity.Attachments.Clear();

            if (request.Attachment.Any())
            {
                foreach (var file in request.Attachment)
                {
                    var fileUrl = await _uploadService.UploadImageAsync(file, "CorrectionTask");

                    entity.Attachments.Add(new TaskCorrectionAttachment
                    {
                        FileUrl = fileUrl
                    });
                }
            }


            await _unitOfWork.Repository<TaskCorrection>().UpdateAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            var dto = await _mediator.Send(new GetTaskCorrectionByIdTeacherQuery { TaskStudentId = entity.TaskStudentId });

            return TeacherResponseResult<TaskCorrectionDto>.Success(dto.Data, _localizer["UPDATED_SUCCESSFULLY"]);

        }
    }
}