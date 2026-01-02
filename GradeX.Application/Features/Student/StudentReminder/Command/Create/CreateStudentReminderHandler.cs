
using GradeX.Application.Features.Student.StudentReminder.Dto;
using GradeX.Application.Features.Student.StudentReminder.Query.GetById;
using GradeX.Application.Features.Student.StudentReminder.Query.GetByStudentId;
using GradeX.Application.Helpers.UploadHelper;
using Microsoft.AspNetCore.Hosting;

namespace GradeX.Application.Features.Student.StudentReminder.Command.Create
{
    public class CreateStudentReminderHandler(IUnitOfWork _unitOfWork, IWebHostEnvironment _hosting , IMediator _mediator) : IRequestHandler<CreateStudentReminderCommand, 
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
                    var path = await Upload.UploadFileSmartAsync(
                    attachment, _hosting, "StudentReminder/" + Guid.NewGuid() + "Attachments");

                    if (path == "نوع الملف غير مسموح." || path == "حجم الملف كبير." || path == "الملف فارغ.")
                    {
                        return ResponseResult<StudentReminderDto>.Error(path);
                    }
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

            return ResponseResult<StudentReminderDto>.Success(dto.Data, "ADDED_SUCCESSFULY");
        }
    }
}
