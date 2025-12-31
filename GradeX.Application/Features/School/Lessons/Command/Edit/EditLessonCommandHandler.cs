using GradeX.Application.Features.School.Lessons.Dto;
using GradeX.Application.Features.School.Lessons.Queries.GetById;
using GradeX.Application.Helpers.UploadHelper;
using Microsoft.AspNetCore.Hosting;

namespace GradeX.Application.Features.School.Lessons.Command.Edit
{
    public class EditLessonCommandHandler(IUnitOfWork _unitOfWork, IWebHostEnvironment _hosting, IMediator _mediator)
        : IRequestHandler<EditLessonCommand, ResponseResult<LessonDto>>
    {
        public async Task<ResponseResult<LessonDto>> Handle(EditLessonCommand request, CancellationToken cancellationToken)
        {
            var dto = request.LessonDto;

            var entity = _unitOfWork.Repository<Domain.Entities.School.Lesson.Lessons>()
                .GetAllAsTracking(l => l.Id == request.Id)
                .FirstOrDefault();
            if(entity == null)
            {
                return ResponseResult<LessonDto>.Error("NOT_FOUND");
            }
            entity.MaterialId = dto.MaterialId;
            entity.TeacherId = dto.TeacherId;
            entity.BookId = dto.BookId;
            entity.SchoolBranchesId = dto.SchoolBranchesId;
            entity.GradeId = dto.GradeId;
            entity.ClassworkFromPage = dto.ClassworkFromPage;
            entity.ClassworkToPage = dto.ClassworkToPage;
            entity.HomeworkFromPage = dto.HomeworkFromPage;
            entity.HomeworkToPage = dto.HomeworkToPage;
            entity.HomeworkDescriptionAr = dto.HomeworkDescriptionAr;
            entity.HomeworkDescriptionEn = dto.HomeworkDescriptionEn;
            entity.StartTime = dto.StartTime;
            entity.EndTime = dto.EndTime;
            entity.Date = dto.Date;
            entity.ClassroomId = dto.ClassroomId;
            entity.IsHomeworkForAllStudents = dto.IsHomeworkForAllStudents;

            await _unitOfWork.Repository<Domain.Entities.School.Lesson.LessonsStudent>()
                .DeleteRangeAsync(entity.LessonsStudent);

            var studentIds = entity.LessonsStudent ??= new List<Domain.Entities.School.Lesson.LessonsStudent>();
            if (request.LessonDto.IsHomeworkForAllStudents == true)
            {
                var studentIdList = await _unitOfWork.Repository<Domain.Entities.Students.Student>()
                    .GetAllAsNoTracking(s => s.ClassroomId == request.LessonDto.ClassroomId)
                    .Select(s => s.Id)
                    .ToListAsync(cancellationToken);

                foreach (var studentId in studentIdList)
                {
                    entity.LessonsStudent.Add(new Domain.Entities.School.Lesson.LessonsStudent
                    {
                        StudentId = studentId
                    });
                }
            }
            else
            {
                if (dto.LessonsStudent != null)
                {
                    foreach (var lsDto in dto.LessonsStudent)
                    {
                        entity.LessonsStudent.Add(new Domain.Entities.School.Lesson.LessonsStudent
                        {
                            StudentId = lsDto.StudentId
                        });
                    }
                }
            }

            var existingAttachments = entity.Attachments.ToList();

            var oldFiles = dto.Attachments?
                .Where(a => !string.IsNullOrEmpty(a.OldFile))
                .Select(a => a.OldFile)
                .ToList() ?? new List<string>();

            var attachmentsToDelete = existingAttachments
                .Where(e => !oldFiles.Contains(e.FileUrl))
                .ToList();

            if (attachmentsToDelete.Any())
            {
                await _unitOfWork.Repository<Domain.Entities.School.Lesson.LessonsAttachment>()
                    .DeleteRangeAsync(attachmentsToDelete);
            }

            foreach (var attachment in dto.Attachments ?? Enumerable.Empty<CreateLessonsAttachmentDto>())
            {
                var path = await Upload.UploadFileSmartAsync(
                    attachment.FileUrl,
                    _hosting,
                    "Lessons/" + Guid.NewGuid() + "Attachments");

                if (path == "نوع الملف غير مسموح." ||
                    path == "حجم الملف كبير." ||
                    path == "الملف فارغ.")
                {
                    return ResponseResult<LessonDto>.Error(path);
                }
                entity.Attachments.Add(new Domain.Entities.School.Lesson.LessonsAttachment
                {
                    FileName = attachment.FileName,
                    FileUrl = path
                });
            }
            
            await _unitOfWork.Repository<Domain.Entities.School.Lesson.Lessons>().UpdateAsync(entity);

            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            var result = await _mediator.Send(new GetLessonByIdQuery { Id = entity.Id });

            return Ardalis.Result.Result.Success(result, "UPDATED0_SUCCESSFULY");
        }
    }
}
