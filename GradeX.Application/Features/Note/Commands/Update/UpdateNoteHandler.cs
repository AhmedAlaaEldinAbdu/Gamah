using GradeX.Application.Features.Notes.Queries.GetById;

namespace GradeX.Application.Features.Notes.Commands.Update
{
    public class UpdateNoteHandler(
        IUploadService _uploadService, IUnitOfWork _unitOfWork, IMediator _mediator, IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<UpdateNoteCommand, ResponseResult<NoteDto>>
    {
        public async Task<ResponseResult<NoteDto>> Handle(UpdateNoteCommand request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.Repository<Note>().GetByIdAsync(request.Id);

            if (entity == null)
                return ResponseResult<NoteDto>.Error(_localizer["NOT_FOUND"]);

            entity.SchoolBranchesId = request.SchoolBranchesId;

            entity.StudentId = request.StudentId;
            entity.note = request.note;
            entity.NoteType = request.NoteType;
            entity.NoteAttachments = new List<NoteAttachment>();



            await _unitOfWork.Repository<NoteAttachment>().DeleteRangeAsync(entity.NoteAttachments);
            entity.NoteAttachments.Clear();
            // Attachments
            if (request.Attachments != null && request.Attachments.Any())
            {
                foreach (var file in request.Attachments.Where(f => f != null && f.Length > 0))
                {
                    var fileUrl = await _uploadService.UploadImageAsync(file, "MessageAtachment");

                    entity.NoteAttachments.Add(new NoteAttachment
                    {
                        fileUrl = fileUrl,
                        fileName = file.FileName
                    });
                }
            }

            await _unitOfWork.Repository<Note>().UpdateAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            var dto = await _mediator.Send(new GetNoteByIdQuery { Id = entity.Id });

            return ResponseResult<NoteDto>.Success(dto.Data, _localizer["UPDATED_SUCCESSFULLY"]);

        }
    }
}