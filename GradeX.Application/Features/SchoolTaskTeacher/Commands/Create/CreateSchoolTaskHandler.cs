using GradeX.Application.Features.SchoolTasks.Queries.GetById;

namespace GradeX.Application.Features.SchoolTasks.Commands.Create

{
    public class CreateSchoolTaskTeacherHandler(
        IUploadService _uploadService, IUnitOfWork _unitOfWork, IMediator _mediator, IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<CreateSchoolTaskTeacherCommand, TeacherResponseResult<SchoolTaskDto>>
    {


        public async Task<TeacherResponseResult<SchoolTaskDto>> Handle(CreateSchoolTaskTeacherCommand request, CancellationToken cancellationToken)
        {


            // ===============================
            // 1️⃣ Create SchoolTask
            // ===============================
            var schoolTask = new Domain.Entities.Tasks.SchoolTask
            {
                GradeId = request.GradeId,
                ClassroomId = request.ClassroomId,
                MaterialId = request.MaterialId,
                NameAr = request.NameAr,
                NameEn = request.NameEn,
                TaskType = request.TaskType,
                Date = request.Date,
                DeliveryDate = request.DeliveryDate,
                StartPageNumber = request.StartPageNumber,
                EndPageNumber = request.EndPageNumber,
                DescriptionAr = request.DescriptionAr,
                DescriptionEn = request.DescriptionEn,
                AssignmentType = request.AssignmentType,
                SchoolBranchesId = request.SchoolBranchesId,
            };

            await _unitOfWork.Repository<Domain.Entities.Tasks.SchoolTask>().AddAsync(schoolTask);

            // ===============================
            // 2️⃣ Upload Task Attachments
            // ===============================

            if (request.Attachment.Any())
            {
                foreach (var file in request.Attachment)
                {
                    var fileUrl = await _uploadService.UploadImageAsync(file, "ShcoolTask");

                    schoolTask.Attachments.Add(new SchoolTaskAttachment
                    {
                        FileUrl = fileUrl
                    });
                }
            }

            // ===============================
            // 3️⃣ Assign Students
            // ===============================
            List<Guid> studentIds;

            if (request.AssignmentType == AssignmentType.AllStudents)
            {
                studentIds = await _unitOfWork.Repository<Domain.Entities.Students.Student>()
                    .GetAllAsNoTracking(s => s.ClassroomId == request.ClassroomId)
                    .Select(s => s.Id)
                    .ToListAsync(cancellationToken);
            }
            else
            {
                studentIds = request.StudentIds;
            }

            foreach (var studentId in studentIds)
            {
                schoolTask.TaskStudents.Add(new TaskStudent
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
                new GetSchoolTaskByIdTeacherQuery { Id = schoolTask.Id },
                cancellationToken);

            return TeacherResponseResult<SchoolTaskDto>
                .Success(dto.Data, _localizer["ADDED_SUCCESSFULLY"]);
        }
    }

}
