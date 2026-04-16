using GradeX.Application.Features.School.Lessons.Dto;
using GradeX.Application.Features.School.Lessons.Queries.GetById;

namespace GradeX.Application.Features.School.Lessons.Command.Insert
{
    public class InsertLessonCommandHandler(
        IUnitOfWork _unitOfWork, IUploadService _uploadService, IMediator _mediator, IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<InsertLessonCommand, ResponseResult<LessonDto>>
    {
        public async Task<ResponseResult<LessonDto>> Handle(InsertLessonCommand request, CancellationToken cancellationToken)
        {
            var dto = request.LessonDto;

            var entity = new Domain.Entities.School.Lesson.Lessons
            {
                MaterialId = dto.MaterialId,
                TeacherId = dto.TeacherId,
                BookId = dto.BookId,
                SchoolBranchesId = dto.SchoolBranchesId,
                GradeId = dto.GradeId,
                ClassworkFromPage = dto.ClassworkFromPage,
                ClassworkToPage = dto.ClassworkToPage,
                HomeworkFromPage = dto.HomeworkFromPage,
                HomeworkToPage = dto.HomeworkToPage,
                HomeworkDescription = dto.HomeworkDescription,
                HomeworkName = dto.HomeworkName,
                BookNote = dto.BookNote,
                ClassworkNote = dto.ClassworkNote,
                
                StartTime = dto.StartTime,
                EndTime = dto.EndTime,
                Date = dto.Date,
                ClassroomId = dto.ClassroomId,
                IsHomeworkForAllStudents = dto.IsHomeworkForAllStudents
            };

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

            if (dto.Attachments?.Any() == true)
            {
                foreach (var attachment in dto.Attachments)
                {
                    var path = await _uploadService.UploadFileSmartAsync(
                     attachment.FileUrl, "Lessons/" + Guid.NewGuid() + "Attachments");

                    entity.Attachments.Add(new Domain.Entities.School.Lesson.LessonsAttachment
                    {
                        FileName = attachment.FileName,
                        FileUrl = path
                    });
                }
            }

            await _unitOfWork.Repository<Domain.Entities.School.Lesson.Lessons>().AddAsync(entity);

            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            var result = await _mediator.Send(new GetLessonByIdQuery { Id = entity.Id });

            return Ardalis.Result.Result.Success(result, _localizer["ADDED_SUCCESSFULY"]);
        }
    }
}
