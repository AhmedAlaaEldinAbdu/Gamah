
namespace GradeX.Application.Features.Notes.Queries.GetById
{
    public class GetNoteByIdHandler(IUnitOfWork _unitOfWork,IStringLocalizer<SharedResource> _localizer) : IRequestHandler<GetNoteByIdQuery, ResponseResult<NoteDto>>
    {


        public async Task<ResponseResult<NoteDto>> Handle(GetNoteByIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var entity = await _unitOfWork.Repository<Note>()
                            .GetAllAsTracking(x => x.Id == request.Id)
                            .Select(x => new NoteDto
                            {
                                Id = x.Id,
                                StudentId = x.StudentId,
                                SchoolBranchesId = x.SchoolBranchesId,
                                StudentName = x.Student.FirstName + " " + x.Student.SecondName + " " + x.Student.ThirdName + " " + x.Student.FourthName,
                                StudentPicture = x.Student.ProfilePicture,
                                note = x.note,
                                NoteType = x.NoteType,
                                Attachments = x.NoteAttachments.Select(a => new MessageAttachmentDto
                                {
                                    Id = a.Id,
                                    FileName = a.fileName,
                                    FileUrl = a.fileUrl,
                                }).ToList(),
                            })
                            .FirstOrDefaultAsync(cancellationToken);






                if (entity == null)
                    return ResponseResult<NoteDto>.Error(_localizer["NOT_FOUND"]);


                return ResponseResult<NoteDto>.Success(entity, _localizer["RETRIEVED_SUCCESSFULLY"]);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }

}