using GradeX.Application.Features.TaskStudents.Queries.GetById;
using GradeX.Application.Helpers.UploadHelper;
using GradeX.Domain.Entities.Tasks;
using Microsoft.AspNetCore.Hosting;

namespace GradeX.Application.Features.TaskStudents.Commands.Update
{
    public class UpdateTaskStudentHandler(IWebHostEnvironment _hosting, IUnitOfWork _unitOfWork, IMapper _mapper, IMediator _mediator) : IRequestHandler<UpdateTaskStudentCommand, ResponseResult<TaskStudentDto>>
    {


        public async Task<ResponseResult<TaskStudentDto>> Handle(UpdateTaskStudentCommand request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.Repository<TaskStudent>().GetByIdAsync(request.Id);

            if (entity == null)
                return ResponseResult<TaskStudentDto>.Error("NOT_FOUND");
            entity.Attachments.Clear();
            if (request.Attachment.Any())
            {
                foreach (var file in request.Attachment)
                {
                    var fileUrl = await Upload.UploadImage(file, _hosting, "ShcoolTask");

                    entity.Attachments.Add(new TaskSubmissionAttachment
                    {
                        FileUrl = fileUrl
                    });
                }
            }


            entity.SubmissionStatus= SubmissionStatus.Submitted;
            await _unitOfWork.Repository<TaskStudent>().UpdateAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            var dto = await _mediator.Send(new GetTaskStudentByIdQuery { Id = entity.Id });

            return ResponseResult<TaskStudentDto>.Success(dto.Data, "UPDATED_SUCCESSFULLY");

        }
    }

}