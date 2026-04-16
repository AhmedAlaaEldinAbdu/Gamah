using GradeX.Application.Features.School.Lessons.Dto;
using GradeX.Application.Features.School.Lessons.Queries.GetById;

namespace GradeX.Application.Features.School.Lessons.Command.Edit
{
    public class EditLessonCommandHandler(
        IUnitOfWork _unitOfWork,
        IUploadService _uploadService,
        IMediator _mediator, IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<EditLessonCommand, ResponseResult<List<LessonDto>>>
    {
        public async Task<ResponseResult<List<LessonDto>>> Handle(
            EditLessonCommand request,
            CancellationToken cancellationToken)
        {
            var resultList = new List<LessonDto>();

            foreach (var dto in request.Lessons)
            {
                var entity = _unitOfWork.Repository<Domain.Entities.School.Lesson.Lessons>()
                    .GetAllAsTracking(l => l.Id == dto.Id)
                    .FirstOrDefault();

                if (entity == null)
                    continue;

                #region UpdateLesson 
                entity.MaterialId = dto.MaterialId;
                entity.TeacherId = dto.TeacherId;
                entity.BookId = dto.BookId;
                entity.BookNote = dto.BookNote;
                entity.SchoolBranchesId = dto.SchoolBranchesId;
                entity.GradeId = dto.GradeId;
                entity.ClassworkFromPage = dto.ClassworkFromPage;
                entity.ClassworkToPage = dto.ClassworkToPage;
                entity.ClassworkNote = dto.ClassworkNote;
                entity.HomeworkFromPage = dto.HomeworkFromPage;
                entity.HomeworkToPage = dto.HomeworkToPage;
                entity.HomeworkDescription = dto.HomeworkDescription;
                entity.HomeworkName = dto.HomeworkName;
                entity.StartTime = dto.StartTime;
                entity.EndTime = dto.EndTime;
                entity.Date = dto.Date;
                entity.ClassroomId = dto.ClassroomId;
                entity.IsHomeworkForAllStudents = dto.IsHomeworkForAllStudents;
                #endregion

                #region UpdateStudents
                await _unitOfWork.Repository<Domain.Entities.School.Lesson.LessonsStudent>()
                    .DeleteRangeAsync(entity.LessonsStudent);

                entity.LessonsStudent = new List<Domain.Entities.School.Lesson.LessonsStudent>();

                if (dto.IsHomeworkForAllStudents)
                {
                    var studentIds = await _unitOfWork.Repository<Domain.Entities.Students.Student>()
                        .GetAllAsNoTracking(s => s.ClassroomId == dto.ClassroomId)
                        .Select(s => s.Id)
                        .ToListAsync(cancellationToken);

                    foreach (var studentId in studentIds)
                    {
                        entity.LessonsStudent.Add(new Domain.Entities.School.Lesson.LessonsStudent
                        {
                            StudentId = studentId
                        });
                    }
                }
                else if (dto.LessonsStudent?.Any() == true)
                {
                    foreach (var student in dto.LessonsStudent)
                    {
                        entity.LessonsStudent.Add(new Domain.Entities.School.Lesson.LessonsStudent
                        {
                            StudentId = student.StudentId
                        });
                    }
                }
                #endregion

                #region UpdateAttachments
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

                foreach (var attachment in dto.Attachments ?? Enumerable.Empty<EditLessonsAttachmentDto>())
                {
                    if (attachment.FileUrl == null)
                        continue;

                    var path = await _uploadService.UploadFileSmartAsync(
                        attachment.FileUrl,
                        $"Lessons/{Guid.NewGuid()}Attachments");

                    entity.Attachments.Add(new Domain.Entities.School.Lesson.LessonsAttachment
                    {
                        FileName = attachment.FileName,
                        FileUrl = path
                    });
                }
                #endregion

                await _unitOfWork.Repository<Domain.Entities.School.Lesson.Lessons>()
                    .UpdateAsync(entity);

                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitAsync();

                var lessonResponse = await _mediator.Send(
                new GetLessonByIdQuery { Id = entity.Id },
                cancellationToken);

                if (lessonResponse?.Data != null)
                {
                    resultList.Add(lessonResponse.Data);
                }

            }

            return ResponseResult<List<LessonDto>>
                .Success(resultList, _localizer["UPDATED_SUCCESSFULLY"]);
        }
    }
}