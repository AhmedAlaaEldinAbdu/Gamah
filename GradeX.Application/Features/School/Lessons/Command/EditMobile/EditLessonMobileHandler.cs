


using GradeX.Application.Common.Response.Exceptions;
using GradeX.Application.Features.School.Lessons.Dto;
using GradeX.Application.Features.School.Lessons.Queries.GetById;
using GradeX.Application.Features.School.Lessons.Queries.GetByIdMobile;

namespace GradeX.Application.Features.School.Lessons.Command.EditMobile
{
    public class EditLessonMobileHandler
        (IUnitOfWork _unitOfWork,
        IUploadService _uploadService,
        IMediator _mediator, IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<EditLessonMobileCommand, TeacherResponseResult<GetLessonByIdMobileResponse>>
    {
        public async Task<TeacherResponseResult<GetLessonByIdMobileResponse>> Handle(EditLessonMobileCommand request, CancellationToken cancellationToken)
        {
            var entity = _unitOfWork.Repository<Domain.Entities.School.Lesson.Lessons>()
                   .GetAllAsTracking(l => l.Id == request.Id)
                   .FirstOrDefault();

            if (entity == null)
                throw new NotFoundException(_localizer["NOT_FOUND"]);

            #region UpdateLesson 

            entity.BookId = request.Request.BookId;
            entity.ClassworkFromPage = request.Request.ClassworkFromPage;
            entity.ClassworkToPage = request.Request.ClassworkToPage;
            entity.ClassworkNote = request.Request.ClassworkNote;
            entity.HomeworkFromPage = request.Request.HomeworkFromPage;
            entity.HomeworkToPage = request.Request.HomeworkToPage;
            entity.IsHomeworkForAllStudents = request.Request.IsHomeworkForAllStudents;
            entity.HomeworkNote = request.Request.HomeworkNote;
            entity.HomeworkDescriptionAr = request.Request.HomeworkDescriptionAr ;
            entity.HomeworkDescriptionEn = request.Request.HomeworkDescriptionEn;
            entity.HomeworkName = request.Request.HomeworkName;
            #endregion

            #region UpdateStudents
            await _unitOfWork.Repository<Domain.Entities.School.Lesson.LessonsStudent>()
                .DeleteRangeAsync(entity.LessonsStudent);

            entity.LessonsStudent = new List<Domain.Entities.School.Lesson.LessonsStudent>();

            if (request.Request.IsHomeworkForAllStudents)
            {
                var studentIds = await _unitOfWork.Repository<Domain.Entities.Students.Student>()
                    .GetAllAsNoTracking(s => s.ClassroomId == entity.ClassroomId)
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
            else if (request.Request.LessonsStudents?.Any() == true)
            {
                
                foreach (var student in request.Request.LessonsStudents)
                {
                    entity.LessonsStudent.Add(new Domain.Entities.School.Lesson.LessonsStudent
                    {
                        StudentId = student
                    });
                }
            }
            #endregion

            #region UpdateAttachments
            var existingAttachments = entity.Attachments.ToList();

            var oldFiles = request.Request.AttachmentDtos?
                .Where(a => !string.IsNullOrEmpty(a.OldFile))
                .Select(a => a.OldFile)
                .ToList() ?? new List<string>();

            

            foreach (var attachment in request.Request.AttachmentDtos ?? Enumerable.Empty<EditLessonsAttachmentDto>())
            {
                var attachmentsToDelete = existingAttachments
                .Where(e => !oldFiles.Contains(e.FileUrl))
                .ToList();

                if (attachmentsToDelete.Any())
                {
                    await _unitOfWork.Repository<Domain.Entities.School.Lesson.LessonsAttachment>()
                        .DeleteRangeAsync(attachmentsToDelete);
                }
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
            var result = await _mediator.Send(new GetLessonByIdMobileQuery(entity.Id));

            return TeacherResponseResult<GetLessonByIdMobileResponse>.Success(result.Data, _localizer[""]);
        }
    }
}
