using GradeX.Application.Common.Response.Exceptions;
using GradeX.Application.Features.SchoolTasks.Commands.Update;
using GradeX.Application.Features.SchoolTasks.Queries.GetById;

public class UpdateSchoolTaskTeacherHandler(
    IUploadService _uploadService,
    IUnitOfWork _unitOfWork,
    IStringLocalizer<SharedResource> _localizer,
    IMediator _mediator)
    : IRequestHandler<UpdateSchoolTaskTeacherCommand, TeacherResponseResult<SchoolTaskDto>>
{
    public async Task<TeacherResponseResult<SchoolTaskDto>> Handle(
        UpdateSchoolTaskTeacherCommand request,
        CancellationToken cancellationToken)
    {
        var entity = await _unitOfWork.Repository<SchoolTask>()
            .GetByIdAsync(request.Id);

        if (entity == null)
            throw new NotFoundException(_localizer["NOT_FOUND"]);

        // ===============================
        // 1️⃣ Update Basic Data
        // ===============================
        entity.NameAr = request.NameAr;
        entity.NameEn = request.NameEn;
        entity.TaskType = request.TaskType;
        entity.Date = request.Date;
        entity.DeliveryDate = request.DeliveryDate;
        entity.StartPageNumber = request.StartPageNumber;
        entity.EndPageNumber = request.EndPageNumber;
        entity.DescriptionAr = request.DescriptionAr;
        entity.DescriptionEn = request.DescriptionEn;
        entity.AssignmentType = request.AssignmentType;
        entity.GradeId = request.GradeId;
        entity.SchoolBranchesId = request.SchoolBranchesId;


        // ===============================
        // 2️⃣ Update Attachments
        // ===============================
        // ===============================
        // Update Attachments (Smart)
        // ===============================
        entity.Attachments.Clear();

        // 1️⃣ Keep existing attachments
        foreach (var url in request.AttachmentUrls)
        {
            entity.Attachments.Add(new SchoolTaskAttachment
            {
                FileUrl = url
            });
        }

        // 2️⃣ Add new uploaded files
        if (request.Attachment.Any())
        {
            foreach (var file in request.Attachment)
            {
                var fileUrl = await _uploadService.UploadImageAsync(file, "ShcoolTask");

                entity.Attachments.Add(new SchoolTaskAttachment
                {
                    FileUrl = fileUrl
                });
            }
        }

        // ===============================
        // 3️⃣ Update Students
        // ===============================
        await _unitOfWork.Repository<TaskStudent>()
            .DeleteRangeAsync(entity.TaskStudents);

        List<Guid> studentIds;

        if (request.AssignmentType == AssignmentType.AllStudents)
        {
            studentIds = await _unitOfWork.Repository<Student>()
                .GetAllAsNoTracking(s => s.ClassroomId == entity.ClassroomId)
                .Select(s => s.Id)
                .ToListAsync(cancellationToken);
        }
        else
        {
            studentIds = request.StudentIds;
        }

        foreach (var studentId in studentIds)
        {
            entity.TaskStudents.Add(new TaskStudent
            {
                StudentId = studentId,
                SubmissionStatus = SubmissionStatus.NotSubmitted
            });
        }

        // ===============================
        // 4️⃣ Save
        // ===============================
        await _unitOfWork.SaveChangesAsync();
        await _unitOfWork.CommitAsync();

        // ===============================
        // 5️⃣ Return DTO
        // ===============================
        var dto = await _mediator.Send(
            new GetSchoolTaskByIdTeacherQuery { Id = entity.Id },
            cancellationToken);

        return TeacherResponseResult<SchoolTaskDto>
            .Success(dto.Data, _localizer["UPDATED_SUCCESSFULLY"]);
    }
}
