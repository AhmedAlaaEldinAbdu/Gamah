using GradeX.Application.Features.TeacherNotes.Queries.GetById;
using GradeX.Application.Helpers.UploadHelper;
using Microsoft.AspNetCore.Hosting;

namespace GradeX.Application.Features.TeacherNotes.Commands.Create

{
    public class CreateTeacherNoteHandler(IWebHostEnvironment _hosting, IUnitOfWork _unitOfWork, IMapper _mapper, IMediator _mediator) : IRequestHandler<CreateTeacherNoteCommand, TeacherResponseResult<TeacherNoteDto>>
    {


        public async Task<TeacherResponseResult<TeacherNoteDto>> Handle(CreateTeacherNoteCommand request, CancellationToken cancellationToken)
        {


            var entity = new Note
            {
                ClassroomId = request.ClassroomId,
                GradeId = request.GradeId,
                TeacherId = request.TeacherId,
                note = request.note,
                NoteType = request.NoteType,
                SendType = request.SendType,
            };
            List<Guid> studentIds;

            if (request.SendType == SendType.SelectedStudents)
            {
                studentIds = request.StudentIds?
                    .Where(x => x != Guid.Empty)
                    .Distinct()
                    .ToList()
                    ?? new List<Guid>();
            }
            else if (request.SendType == SendType.AllClassroomStudents)
            {
                studentIds = _unitOfWork.Repository<Domain.Entities.Students.Student>()
                    .GetAllAsNoTracking(x =>
                        x.ClassroomId == request.ClassroomId &&
                        x.GradeId == request.GradeId)
                    .Select(x => x.Id)
                    .ToList();
            }
            else
            {
                throw new ApplicationException("INVALID_MESSAGE_TYPE");
            }

            entity.NoteStudents = studentIds
                .Select(id => new NoteStudents
                {
                    StudentId = id
                })
                .ToList();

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

            var dto = await _mediator.Send(new GetTeacherNoteByIdQuery { Id = entity.Id });

            return TeacherResponseResult<TeacherNoteDto>.Success(dto.Data, "ADDED_SUCCESSFULY");
        }
    }

}
