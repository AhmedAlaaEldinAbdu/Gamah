using GradeX.Application.Features.Messages.Queries.GetById;

namespace GradeX.Application.Features.Messages.Commands.Update
{
    public class UpdateMessageHandler(
        IUploadService _uploadService, IUnitOfWork _unitOfWork, IMediator _mediator, IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<UpdateMessageCommand, ResponseResult<MessageDto>>
    {
        public async Task<ResponseResult<MessageDto>> Handle(UpdateMessageCommand request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.Repository<Message>().GetByIdAsync(request.Id);

            if (entity == null)
                return ResponseResult<MessageDto>.Error(_localizer["NOT_FOUND"]);
            entity.SchoolBranchesId = request.SchoolBranchesId;
            entity.StudentId = request.StudentId;
            entity.message = request.message;

            await _unitOfWork.Repository<MessageTeachers>().DeleteRangeAsync(entity.MessageTeachers);
            entity.MessageTeachers.Clear();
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

            await _unitOfWork.Repository<MessageAtachment>().DeleteRangeAsync(entity.MessageAtachments);
            entity.MessageAtachments.Clear();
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



            await _unitOfWork.Repository<Message>().UpdateAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            var dto = await _mediator.Send(new GetMessageByIdQuery { Id = entity.Id });

            return ResponseResult<MessageDto>.Success(dto.Data, _localizer["UPDATED_SUCCESSFULLY"]);

        }
    }

}