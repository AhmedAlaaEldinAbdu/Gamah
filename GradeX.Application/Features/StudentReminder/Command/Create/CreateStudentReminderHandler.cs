using GradeX.Application.Features.StudentReminder.Dto;
using GradeX.Application.Features.StudentReminder.Query.GetById;

namespace GradeX.Application.Features.StudentReminder.Command.Create
{
    public class CreateStudentReminderHandler(
        IUnitOfWork _unitOfWork, IUploadService _uploadService, IMediator _mediator, IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<CreateStudentReminderCommand,
        ResponseResult<StudentReminderDto>>
    {
        public async Task<ResponseResult<StudentReminderDto>> Handle(CreateStudentReminderCommand request, CancellationToken cancellationToken)
        {
            var entity = new Domain.Entities.Students.StudentReminder.StudentReminder();
            entity.StudentId = request.Dto.StudentId;
            entity.SchoolBrancheId = request.Dto.SchoolBrancheId;
            entity.IsPermanent = request.Dto.IsPermanent;
            entity.StartDate = request.Dto.StartDate;
            entity.EndDate = request.Dto.EndDate;
            entity.Description = request.Dto.Description;

            if (request.Dto.Attachments != null)
            {
                foreach (var attachment in request.Dto.Attachments)
                {
                    var path = await _uploadService.UploadFileSmartAsync(
                    attachment, "StudentReminder/" + Guid.NewGuid() + "Attachments");

                    entity.Attachments.Add(new Domain.Entities.Students.StudentReminder.StudentReminderAttachment()
                    {
                        FileName = attachment.FileName,
                        FileUrl = path,
                    });
                }
            }

            await _unitOfWork.Repository<Domain.Entities.Students.StudentReminder.StudentReminder>().AddAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            var dto = await _mediator.Send(new GetStudentReminderByIdQuery(entity.Id));

            return ResponseResult<StudentReminderDto>.Success(dto.Data, _localizer["ADDED_SUCCESSFULY"]);
        }
    }
}
