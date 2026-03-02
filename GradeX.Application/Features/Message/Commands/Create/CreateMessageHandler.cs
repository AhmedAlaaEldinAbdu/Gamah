using GradeX.Application.Features.Messages.Queries.GetById;
using GradeX.Application.Helpers.UploadHelper;
using Microsoft.AspNetCore.Hosting;

namespace GradeX.Application.Features.Messages.Commands.Create

{
    public class CreateMessageHandler(
        IUploadService _uploadService, IUnitOfWork _unitOfWork, IMediator _mediator, IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<CreateMessageCommand, ResponseResult<MessageDto>>
    {
        public async Task<ResponseResult<MessageDto>> Handle(CreateMessageCommand request, CancellationToken cancellationToken)
        {

            var entity = new Message
            {
                SchoolBranchesId = request.SchoolBranchesId,
                StudentId = request.StudentId,
                message = request.message,

                // مهم: نضمن إن الليست متعملها Initialize
                MessageTeachers = new List<MessageTeachers>(),
                MessageAtachments = new List<MessageAtachment>()
            };

            // Teachers
            if (request.TeacherIds != null && request.TeacherIds.Any())
            {
                entity.MessageTeachers = request.TeacherIds
                    .Where(id => id != Guid.Empty)
                    .Distinct()
                    .Select(teacherId => new MessageTeachers
                    {
                        TeacherId = teacherId
                    })
                    .ToList();
            }

            // Attachments
            if (request.Atachments != null && request.Atachments.Any())
            {
                foreach (var file in request.Atachments.Where(f => f != null && f.Length > 0))
                {
                    var fileUrl = await _uploadService.UploadImageAsync(file, "MessageAtachment");

                    entity.MessageAtachments.Add(new MessageAtachment
                    {
                        fileUrl = fileUrl,
                        fileName = file.FileName
                    });
                }
            }

            await _unitOfWork.Repository<Message>().AddAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            var dto = await _mediator.Send(new GetMessageByIdQuery { Id = entity.Id });

            return ResponseResult<MessageDto>.Success(dto.Data, _localizer["ADDED_SUCCESSFULY"]);
        }
    }

}
