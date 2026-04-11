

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

            await _unitOfWork.Repository<Domain.Entities.School.Lesson.Lessons>().DeleteAsync(entity);

            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            return TeacherResponseResult<Guid>.Success(request.Id, _localizer["DELETED_SUCCESSFULLY"]);
        }
    }
}
