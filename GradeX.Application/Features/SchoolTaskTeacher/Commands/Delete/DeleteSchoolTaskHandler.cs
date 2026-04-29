
using GradeX.Application.Common.Response.Exceptions;

namespace GradeX.Application.Features.SchoolTasks.Commands.Delete
{
    public class DeleteSchoolTaskTeacherHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer) : IRequestHandler<DeleteSchoolTaskTeacherCommand, TeacherResponseResult<Guid>>
    {


        public async Task<TeacherResponseResult<Guid>> Handle(DeleteSchoolTaskTeacherCommand request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.Repository<Domain.Entities.Tasks.SchoolTask>().GetByIdAsync(request.Id);

            if (entity == null)
                throw new NotFoundException(_localizer["NOT_FOUND"]);

            await _unitOfWork.Repository<Domain.Entities.Tasks.SchoolTask>().DeleteAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            return TeacherResponseResult<Guid>.Success(request.Id, _localizer["DELETED_SUCCESSFULLY"]);
        }
    }

}
