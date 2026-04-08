

using GradeX.Application.Common.Response.Exceptions;


namespace GradeX.Application.Features.School.Preparation.Command.DeleteMobile
{
    public class DeletePreparationMobileHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer) :
        IRequestHandler<DeletePreparationMobileCommand, TeacherResponseResult<Guid>>
    {
        public async Task<TeacherResponseResult<Guid>> Handle(DeletePreparationMobileCommand request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.Repository<Domain.Entities.School.Preparation>().GetByIdAsync(request.Id);

            if (entity == null)
                 throw new NotFoundException(_localizer["NOT_FOUND"]);

            await _unitOfWork.Repository<Domain.Entities.School.Preparation>().DeleteAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            return TeacherResponseResult<Guid>.Success(request.Id, _localizer["DELETED_SUCCESSFULLY"]);
        }
    }
}
