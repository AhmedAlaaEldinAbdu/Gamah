using GradeX.Domain.Entities.School.RegistrationAnouncements;

namespace GradeX.Application.Features.School.RegistrationAnouncement.Command.Delete
{
    public class DeleteRegistrationAnouncementHandler(
        IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<DeleteRegistrationAnouncementCommand, ResponseResult<Guid>>
    {
        public async Task<ResponseResult<Guid>> Handle(DeleteRegistrationAnouncementCommand request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.Repository<Domain.Entities.School.RegistrationAnouncements.RegistrationAnouncement>()
                .GetAllAsTracking(x => x.Id == request.Id)
                .FirstOrDefaultAsync(cancellationToken);

            if (entity == null)
                return ResponseResult<Guid>.Error(_localizer["NOT_FOUND"]);

            if (entity.RegistrationAnouncementGrade.Any())
            {
                await _unitOfWork.Repository<RegistrationAnouncementGrade>()
                    .DeleteRangeAsync(entity.RegistrationAnouncementGrade);
            }

            await _unitOfWork.Repository<Domain.Entities.School.RegistrationAnouncements.RegistrationAnouncement>()
                   .DeleteAsync(entity);

            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            return ResponseResult<Guid>.Success(entity.Id, _localizer["DELETED_SUCCESSFULLY"]);
        }
    }
}
