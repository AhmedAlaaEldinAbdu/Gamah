using GradeX.Application.Features.StudentReminder.Dto;

namespace GradeX.Application.Features.StudentReminder.Query.GetById
{
    public class GetStudentReminderByIdHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer) :
        IRequestHandler<GetStudentReminderByIdQuery, ResponseResult<StudentReminderDto>>
    {
        public async Task<ResponseResult<StudentReminderDto>> Handle(GetStudentReminderByIdQuery request, CancellationToken cancellationToken)
        {
            var entity = _unitOfWork.Repository<Domain.Entities.Students.StudentReminder.StudentReminder>()
          .GetAllAsTracking(x =>  x.Id == request.Id)
          .Select(x => new StudentReminderDto()
          {
              Id = x.Id,
              CreatedOn = x.Created,
              Description = x.Description,
              EndDate = x.EndDate,
              StartDate = x.StartDate,
              IsPermanent = x.IsPermanent,
              StudentId = x.StudentId,
              SchoolBrancheId = x.SchoolBrancheId,
              Attachments = x.Attachments.Select(x => new StudentReminderAttachmentDto()
              {
                  FileName = x.FileName,
                  FileUrl = x.FileUrl,
              }).ToList()
          })
          .FirstOrDefault();

            return ResponseResult<StudentReminderDto>.Success(entity, _localizer["RETRIEVED_SUCCESSFULLY"]);
        }
    }
}
