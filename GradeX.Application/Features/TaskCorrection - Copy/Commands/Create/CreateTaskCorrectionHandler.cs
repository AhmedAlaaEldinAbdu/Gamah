using GradeX.Application.Features.TaskCorrections.Queries.GetById;

namespace GradeX.Application.Features.TaskCorrections.Commands.Create

{
    public class CreateTaskCorrectionTeacherHandler(
        IUploadService _uploadService, IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer, IMediator _mediator)
        : IRequestHandler<CreateTaskCorrectionTeacherCommand, TeacherResponseResult<TaskCorrectionDto>>
    {
        public async Task<TeacherResponseResult<TaskCorrectionDto>> Handle(CreateTaskCorrectionTeacherCommand request, CancellationToken cancellationToken)
        {
            var entity = new TaskCorrection
            {
                TaskStudentId = request.TaskStudentId,
                StudentScore = request.StudentScore,
                MaxScore = request.MaxScore,
                CorrectionType = request.CorrectionType,
                Feedback = request.Feedback,
                EvaluationGrade = request.EvaluationGrade
            };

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



            await _unitOfWork.Repository<TaskCorrection>().AddAsync(entity);

            var taskStudent = await _unitOfWork.Repository<TaskStudent>().GetByIdAsync(request.TaskStudentId);
            taskStudent.SubmissionStatus = SubmissionStatus.Corrected;
            await _unitOfWork.Repository<TaskStudent>().UpdateAsync(taskStudent);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            var dto = await _mediator.Send(new GetTaskCorrectionByIdTeacherQuery { TaskStudentId = entity.TaskStudentId });

            return TeacherResponseResult<TaskCorrectionDto>.Success(dto.Data, _localizer["ADDED_SUCCESSFULY"]);
        }
    }

}
