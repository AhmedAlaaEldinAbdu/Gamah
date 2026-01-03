using GradeX.Application.Features.Notes.Queries.GetById;
using GradeX.Application.Helpers.UploadHelper;
using Microsoft.AspNetCore.Hosting;

namespace GradeX.Application.Features.Notes.Commands.Create

{
    public class CreateNoteHandler(IWebHostEnvironment _hosting, IUnitOfWork _unitOfWork, IMapper _mapper, IMediator _mediator) : IRequestHandler<CreateNoteCommand, ResponseResult<NoteDto>>
    {


        public async Task<ResponseResult<NoteDto>> Handle(CreateNoteCommand request, CancellationToken cancellationToken)
        {


            var entity = new Note
            {
                SchoolBranchesId = request.SchoolBranchesId,
                StudentId= request.StudentId,
                note=request.note,
                NoteType = request.NoteType,
                NoteAttachments= new List<NoteAttachment>()
            };

            if (request.Attachments != null && request.Attachments.Any())
            {
                foreach (var file in request.Attachments.Where(f => f != null && f.Length > 0))
                {
                    var fileUrl = await Upload.UploadImage(file, _hosting, "NoteAttachment");

                    entity.NoteAttachments.Add(new NoteAttachment
                    {
                        fileUrl = fileUrl,
                        fileName = file.FileName
                    });
                }
            }
            await _unitOfWork.Repository<Note>().AddAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            var dto = await _mediator.Send(new GetNoteByIdQuery { Id = entity.Id });

            return ResponseResult<NoteDto>.Success(dto.Data, "ADDED_SUCCESSFULY");
        }
    }

}
