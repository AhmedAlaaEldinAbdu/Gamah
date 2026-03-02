using GradeX.Application.Features.TaskCorrections.Queries.GetById;

namespace GradeX.Application.Features.TaskCorrections.Commands.Update
{
    public class UpdateTaskCorrectionHandler(
        IUploadService _uploadService, IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer, IMediator _mediator)
        : IRequestHandler<UpdateTaskCorrectionCommand, ResponseResult<TaskCorrectionDto>>
    {
        public async Task<ResponseResult<TaskCorrectionDto>> Handle(UpdateTaskCorrectionCommand request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.Repository<TaskCorrection>().GetByIdAsync(request.Id);

            if (entity == null)
                return ResponseResult<TaskCorrectionDto>.Error(_localizer["NOT_FOUND"]);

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

            var dto = await _mediator.Send(new GetTaskCorrectionByIdQuery { TaskStudentId = entity.TaskStudentId });

            return ResponseResult<TaskCorrectionDto>.Success(dto.Data, _localizer["UPDATED_SUCCESSFULLY"]);

        }
    }
}