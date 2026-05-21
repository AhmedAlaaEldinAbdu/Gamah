

using GradeX.Application.Common.Response.Exceptions;


namespace GradeX.Application.Features.School.Lessons.Command.DeleteMobile
{
    public class DeleteLessonMobileHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer) :
        IRequestHandler<DeleteLessonMobileCommand, TeacherResponseResult<Guid>>

    {
        public async Task<TeacherResponseResult<Guid>> Handle(DeleteLessonMobileCommand request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.Repository<Domain.Entities.School.Lesson.Lessons>()
               .GetByIdAsync(request.Id);

            if (entity == null)
                throw new NotFoundException(_localizer["NOT_FOUND"]);
            entity.BookId = null;
            entity.BookNote = null;
            entity.ClassworkFromPage =null;
            entity.ClassworkToPage = null;
            entity.ClassworkNote = null;
            entity.HomeworkFromPage = null;
            entity.HomeworkToPage = null;
            entity.HomeworkName = null;
            entity.HomeworkDescription = null;

            if(entity.Attachments.Any())
                await _unitOfWork.Repository<Domain.Entities.School.Lesson.LessonsAttachment>().DeleteRangeAsync(entity.Attachments);
            if (entity.LessonsStudent.Any())
                await _unitOfWork.Repository<Domain.Entities.School.Lesson.LessonsStudent>().DeleteRangeAsync(entity.LessonsStudent);

            await _unitOfWork.Repository<Domain.Entities.School.Lesson.Lessons>().UpdateAsync(entity);

            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            return TeacherResponseResult<Guid>.Success(request.Id, _localizer["DELETED_SUCCESSFULLY"]);
        }
    }
}
