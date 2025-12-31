using GradeX.Application.Features.TaskCorrections.Queries.GetById;
using GradeX.Application.Helpers.UploadHelper;
using GradeX.Domain.Entities.Tasks;
using Microsoft.AspNetCore.Hosting;

namespace GradeX.Application.Features.TaskCorrections.Commands.Update
{
    public class UpdateTaskCorrectionHandler(IWebHostEnvironment _hosting, IUnitOfWork _unitOfWork, IMapper _mapper, IMediator _mediator) : IRequestHandler<UpdateTaskCorrectionCommand, ResponseResult<TaskCorrectionDto>>
    {


        public async Task<ResponseResult<TaskCorrectionDto>> Handle(UpdateTaskCorrectionCommand request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.Repository<TaskCorrection>().GetByIdAsync(request.Id);

            if (entity == null)
                return ResponseResult<TaskCorrectionDto>.Error("NOT_FOUND");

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
                    var fileUrl = await Upload.UploadImage(file, _hosting, "CorrectionTask");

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

            return ResponseResult<TaskCorrectionDto>.Success(dto.Data, "UPDATED_SUCCESSFULLY");

        }
    }

}