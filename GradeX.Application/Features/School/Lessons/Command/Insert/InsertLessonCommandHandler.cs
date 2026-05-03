using GradeX.Application.Features.School.Lessons.Dto;
using GradeX.Application.Features.School.Lessons.Queries.GetById;

namespace GradeX.Application.Features.School.Lessons.Command.Insert
{
    public class InsertLessonCommandHandler(
        IUnitOfWork _unitOfWork,
        IUploadService _uploadService,
        IMediator _mediator,
        IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<InsertLessonCommand, ResponseResult<LessonDto>>
    {
        public async Task<ResponseResult<LessonDto>> Handle(InsertLessonCommand request, CancellationToken cancellationToken)
        {
            var dto = request.LessonDto;

            // 👇 هات التقويم الأكاديمي
            var calendar = await _unitOfWork.Repository<Domain.Entities.School.AcademicCalendar>()
                .GetAllAsNoTracking(x =>
                    x.SchoolBrancheId == dto.SchoolBranchesId &&
                    x.GradeId == dto.GradeId)
                .FirstOrDefaultAsync(cancellationToken);

            var lessons = new List<Domain.Entities.School.Lesson.Lessons>();

            // ✅ حالة: مفيش تقويم → حصة واحدة فقط
            if (calendar == null)
            {
                var singleLesson = await CreateLessonEntity(dto, dto.Date, cancellationToken);
                lessons.Add(singleLesson);
            }
            else
            {
                var today = DateTime.UtcNow.Date;

                var startDate = calendar.StudyStartDate < today
                    ? today
                    : calendar.StudyStartDate;

                var endDate = calendar.StudyEndDate;

                var targetDay = dto.Date.DayOfWeek;

                // 👇 أول يوم مطابق
                var firstDate = startDate;
                while (firstDate.DayOfWeek != targetDay)
                {
                    firstDate = firstDate.AddDays(1);
                }

                // 👇 منع التكرار
                var existingDates = await _unitOfWork.Repository<Domain.Entities.School.Lesson.Lessons>()
                    .GetAllAsNoTracking(x =>
                        x.ClassroomId == dto.ClassroomId &&
                        x.StartTime == dto.StartTime &&
                        x.Date >= startDate &&
                        x.Date <= endDate)
                    .Select(x => x.Date)
                    .ToListAsync(cancellationToken);

                for (var date = firstDate; date <= endDate; date = date.AddDays(7))
                {
                    if (existingDates.Contains(date))
                        continue;

                    var lesson = await CreateLessonEntity(dto, date, cancellationToken);
                    lessons.Add(lesson);
                }
            }

            await _unitOfWork.Repository<Domain.Entities.School.Lesson.Lessons>()
                .AddRangeAsync(lessons);

            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            var firstLessonId = lessons.FirstOrDefault()?.Id;

            var response = firstLessonId != null
                ? await _mediator.Send(new GetLessonByIdQuery { Id = firstLessonId.Value })
                : null;

            return Ardalis.Result.Result.Success(response, _localizer["ADDED_SUCCESSFULY"]);
        }

        // 🔥 Helper
        private async Task<Domain.Entities.School.Lesson.Lessons> CreateLessonEntity(
            CreateLessonDto dto,
            DateTime date,
            CancellationToken cancellationToken)
        {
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
                Date = date,
                ClassroomId = dto.ClassroomId,
                IsHomeworkForAllStudents = dto.IsHomeworkForAllStudents,
                LessonsStudent = new List<Domain.Entities.School.Lesson.LessonsStudent>(),
                Attachments = new List<Domain.Entities.School.Lesson.LessonsAttachment>()
            };

            // 👇 الطلاب
            if (dto.IsHomeworkForAllStudents == true)
            {
                var studentIdList = await _unitOfWork.Repository<Domain.Entities.Students.Student>()
                    .GetAllAsNoTracking(s => s.ClassroomId == dto.ClassroomId)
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
            else if (dto.LessonsStudent != null)
            {
                foreach (var lsDto in dto.LessonsStudent)
                {
                    entity.LessonsStudent.Add(new Domain.Entities.School.Lesson.LessonsStudent
                    {
                        StudentId = lsDto.StudentId
                    });
                }
            }

            // 👇 المرفقات
            if (dto.Attachments?.Any() == true)
            {
                foreach (var attachment in dto.Attachments)
                {
                    var path = await _uploadService.UploadFileSmartAsync(
                        attachment.FileUrl,
                        "Lessons/" + Guid.NewGuid() + "Attachments");

                    entity.Attachments.Add(new Domain.Entities.School.Lesson.LessonsAttachment
                    {
                        FileName = attachment.FileName,
                        FileUrl = path
                    });
                }
            }

            return entity;
        }
    }
}