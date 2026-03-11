

using GradeX.Application.Features.StudentReminder.Dto;

namespace GradeX.Application.Features.StudentReminder.Query.GetByStudentId
{
    public class GetStudentReminderByStudentIdHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer) :
        IRequestHandler<GetStudentReminderByStudentIdQuery, ResponseResult<GetStudentReminderByStudentIdResponse>>
    {
        public async Task<ResponseResult<GetStudentReminderByStudentIdResponse>> Handle(GetStudentReminderByStudentIdQuery request, CancellationToken cancellationToken)
        {
            var list = _unitOfWork.Repository<Domain.Entities.Students.StudentReminder.StudentReminder>()
                      .GetAllAsTracking(x=> x.StudentId == request.StudentId )
                      .Select(x=> new StudentReminderDto()
                      {
                          Id = x.Id,
                          CreatedOn = x.Created,
                          Description = x.Description,
                          EndDate = x.EndDate,
                          StartDate = x.StartDate,
                          IsPermanent = x.IsPermanent,
                          StudentId = request.StudentId,
                          SchoolBrancheId = x.SchoolBrancheId,
                          Attachments = x.Attachments.Select(x => new StudentReminderAttachmentDto()
                          {
                              FileName = x.FileName,
                              FileUrl = x.FileUrl,
                          }).ToList()
                      })
                      .ToList();

            return ResponseResult<GetStudentReminderByStudentIdResponse>.Success(new GetStudentReminderByStudentIdResponse() { StudentReminders = list} , _localizer["RETRIEVED_SUCCESSFULLY"]);
        }
    }
}
