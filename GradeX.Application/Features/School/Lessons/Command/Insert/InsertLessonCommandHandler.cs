using GradeX.Application.Features.School.Lessons.Dto;
using GradeX.Application.Features.School.Lessons.Queries.GetById;
using GradeX.Application.Helpers.UploadHelper;
using Microsoft.AspNetCore.Hosting;

namespace GradeX.Application.Features.School.Lessons.Command.Insert
{
    public class InsertLessonCommandHandler(IUnitOfWork _unitOfWork, IWebHostEnvironment _hosting, IMediator _mediator)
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
                ClassworkFromPage = dto.ClassworkFromPage,
                ClassworkToPage = dto.ClassworkToPage,
                HomeworkFromPage = dto.HomeworkFromPage,
                HomeworkToPage = dto.HomeworkToPage,
                HomeworkDescriptionAr = dto.HomeworkDescriptionAr,
                HomeworkDescriptionEn = dto.HomeworkDescriptionEn,
                StartTime = dto.StartTime,
                EndTime = dto.EndTime,
                Date = dto.Date,
                LKSchoolStageId = dto.LKSchoolStageId,
                ClassroomId = dto.ClassroomId,
                IsHomeworkForAllStudents = dto.IsHomeworkForAllStudents,
                LessonsStudent = dto.LessonsStudent?.Select(lsDto => new Domain.Entities.School.Lesson.LessonsStudent
                {
                    StudentId = lsDto.StudentId
                }).ToList()
            };

            if (dto.Attachments?.Any() == true)
            {
                foreach (var attachment in dto.Attachments)
                {
                    var path = await Upload.UploadFileSmartAsync(
                     attachment.FileUrl, _hosting, "Lessons/" + Guid.NewGuid() + "Attachments");

                    if (path == "نوع الملف غير مسموح." || path == "حجم الملف كبير." || path == "الملف فارغ.")
                    {
                        return ResponseResult<LessonDto>.Error(path);
                    }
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

            return Ardalis.Result.Result.Success(result, "ADDED_SUCCESSFULY");
        }
    }
}
