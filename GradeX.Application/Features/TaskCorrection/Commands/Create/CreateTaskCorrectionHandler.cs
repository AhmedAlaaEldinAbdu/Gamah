using GradeX.Application.Features.TaskCorrections.Queries.GetById;
using GradeX.Application.Helpers.UploadHelper;
using GradeX.Domain.Entities.Tasks;
using Microsoft.AspNetCore.Hosting;

namespace GradeX.Application.Features.TaskCorrections.Commands.Create

{
    public class CreateTaskCorrectionHandler(IWebHostEnvironment _hosting, IUnitOfWork _unitOfWork, IMapper _mapper, IMediator _mediator) : IRequestHandler<CreateTaskCorrectionCommand, ResponseResult<TaskCorrectionDto>>
    {


        public async Task<ResponseResult<TaskCorrectionDto>> Handle(CreateTaskCorrectionCommand request, CancellationToken cancellationToken)
        {

        

            var entity = new TaskCorrection
            {
                TaskStudentId=request.TaskStudentId,
                StudentScore=request.StudentScore,
                MaxScore=request.MaxScore,
                CorrectionType=request.CorrectionType,
                Feedback=request.Feedback,
                EvaluationGrade=request.EvaluationGrade,
                               
            };

            if (request.Attachment.Any())
            {
                foreach (var file in request.Attachment)
                {
                    var fileUrl = await Upload.UploadImage(file, _hosting, "CorrectionTask");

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

            var dto = await _mediator.Send(new GetTaskCorrectionByIdQuery { TaskStudentId = entity.TaskStudentId });

            return ResponseResult<TaskCorrectionDto>.Success(dto.Data, "ADDED_SUCCESSFULY");
        }
    }

}
