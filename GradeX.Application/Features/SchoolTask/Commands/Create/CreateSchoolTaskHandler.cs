using GradeX.Application.Features.SchoolTasks.Queries.GetById;
using GradeX.Application.Helpers.UploadHelper;
using Microsoft.AspNetCore.Hosting;

namespace GradeX.Application.Features.SchoolTasks.Commands.Create

{
    public class CreateSchoolTaskHandler(IWebHostEnvironment _hosting, IUnitOfWork _unitOfWork, IMapper _mapper, IMediator _mediator) : IRequestHandler<CreateSchoolTaskCommand, ResponseResult<SchoolTaskDto>>
    {


        public async Task<ResponseResult<SchoolTaskDto>> Handle(CreateSchoolTaskCommand request, CancellationToken cancellationToken)
        {


            // ===============================
            // 1️⃣ Create SchoolTask
            // ===============================
            var schoolTask = new Domain.Entities.Tasks.SchoolTask
            {
                LKSchoolStageId = request.LKSchoolStageId,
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
                SchoolBranchesId= request.SchoolBranchesId,
            };

            await _unitOfWork.Repository<Domain.Entities.Tasks.SchoolTask>().AddAsync(schoolTask);

            // ===============================
            // 2️⃣ Upload Task Attachments
            // ===============================
           
            if (request.Attachment.Any())
            {
                foreach (var file in request.Attachment)
                {
                    var fileUrl = await Upload.UploadImage(file, _hosting, "ShcoolTask");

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
                new GetSchoolTaskByIdQuery { Id = schoolTask.Id },
                cancellationToken);

            return ResponseResult<SchoolTaskDto>
                .Success(dto.Data, "ADDED_SUCCESSFULLY");
        }
    }

}
