
namespace GradeX.Application.Features.Notes.Queries.GetAll
{
    public class GetAllNoteHandler(IUnitOfWork _unitOfWork,ICurrentUser _currentUser, IStringLocalizer<SharedResource> _localizer) : IRequestHandler<GetAllNotesQuery, ResponseResult<GetAllNoteDto>>
    {


        public async Task<ResponseResult<GetAllNoteDto>> Handle(GetAllNotesQuery request, CancellationToken cancellationToken)
        {
            var pagination = new PaginationResultDto();
            var UserId = _currentUser.Id;

            var items = _unitOfWork.Repository<Note>()
                       .GetAllAsTracking(x=>x.CreatedById==UserId,request.PageIndex, request.PageSize, ref pagination)
                      .Select(x => new NoteDto
                      {
                          Id = x.Id,
                          StudentId= x.StudentId,
                          SchoolBranchesId=x.SchoolBranchesId,
                          StudentName = x.Student.FirstName + " " + x.Student.SecondName + " " + x.Student.ThirdName + " " + x.Student.FourthName,
                          StudentPicture=x.Student.ProfilePicture,
                          note=x.note,
                          NoteType=x.NoteType,
                          Attachments=x.NoteAttachments.Select(a=> new MessageAttachmentDto
                          {
                              Id=a.Id,
                              FileName=a.fileName,
                              FileUrl=a.fileUrl,
                          }).ToList(),
                      })
                        .ToList();



            if (!items.Any())
                return ResponseResult<GetAllNoteDto>.Error(_localizer["NOT_FOUND"]);


            var response = new GetAllNoteDto
            {
                NoteDto = items,
                TotalItems = pagination.TotalItems,
                TotalPages = pagination.TotalPages,
                PageIndex = pagination.PageIndex,
                PageSize = pagination.PageSize
            };

            return ResponseResult<GetAllNoteDto>.Success(response, _localizer["RETRIEVED_SUCCESSFULLY"]);
        }
    }

}