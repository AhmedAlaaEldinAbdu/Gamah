
namespace GradeX.Application.Features.Messages.Queries.GetAll
{
    public class GetAllMessageHandler(IUnitOfWork _unitOfWork,ICurrentUser _currentUser, IStringLocalizer<SharedResource> _localizer) : IRequestHandler<GetAllMessagesQuery, ResponseResult<GetAllMessageDto>>
    {


        public async Task<ResponseResult<GetAllMessageDto>> Handle(GetAllMessagesQuery request, CancellationToken cancellationToken)
        {
            var pagination = new PaginationResultDto();
            var UserId =_currentUser.Id;
            var items = _unitOfWork.Repository<Message>()
                       .GetAllAsTracking(x=>x.CreatedById==UserId, request.PageIndex, request.PageSize, ref pagination)
                      .Select(x => new MessageDto
                      {
                          Id = x.Id,
                          SchoolBranchesId = x.SchoolBranchesId,
                          StudentId = x.StudentId,
                          StudentName = x.Student.FirstName + " " + x.Student.SecondName + " " + x.Student.ThirdName + " " + x.Student.FourthName,
                          StudentPicture=x.Student.ProfilePicture,
                          message = x.message,
                          Teachers = x.MessageTeachers.Select(t => new MessageTeacherDto
                          {
                              Id = t.TeacherId,
                              Name = t.Teacher.User.FullName,

                          }).ToList(),
                          Atachments = x.MessageAtachments.Select(a => new MessageAttachmentDto
                          {
                              Id = a.Id,
                              FileName = a.fileName,
                              FileUrl = a.fileUrl,

                          }).ToList()
                      })
                        .ToList();



            if (!items.Any())
                return ResponseResult<GetAllMessageDto>.Error(_localizer["NOT_FOUND"]);


            var response = new GetAllMessageDto
            {
                MessageDto = items,
                TotalItems = pagination.TotalItems,
                TotalPages = pagination.TotalPages,
                PageIndex = pagination.PageIndex,
                PageSize = pagination.PageSize
            };

            return ResponseResult<GetAllMessageDto>.Success(response, _localizer["RETRIEVED_SUCCESSFULLY"]);
        }
    }

}