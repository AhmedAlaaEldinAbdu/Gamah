using GradeX.Application.Features.School.RegistrationAnouncement.Query.GetById;

namespace GradeX.Application.Features.School.RegistrationAnouncement.Command.Update
{
    public class UpdateRegistrationAnouncementHandler(
        IUnitOfWork _unitOfWork,
        IStringLocalizer<SharedResource> _localizer, IMediator _mediator)
        : IRequestHandler<UpdateRegistrationAnouncementCommand, ResponseResult<RegistrationAnouncementDto>>
    {
        public async Task<ResponseResult<RegistrationAnouncementDto>> Handle(UpdateRegistrationAnouncementCommand request, CancellationToken cancellationToken)
        {
            var dto = request.Dto;

            var entity = await _unitOfWork.Repository<Domain.Entities.School.RegistrationAnouncements.RegistrationAnouncement>()
                .GetAllAsTracking(x => x.Id == dto.Id)
                .Include(x => x.RegistrationAnouncementGrade)
                .FirstOrDefaultAsync(cancellationToken);

            if (entity == null)
                return ResponseResult<RegistrationAnouncementDto>.Error(_localizer["NOT_FOUND"]);

            entity.StartDate = dto.StartDate;
            entity.EndDate = dto.EndDate;
            entity.schoolBranchId = dto.SchoolBranchId;
            entity.RegistrationAnouncementStatus = RegistrationAnouncementStatus.Valid;

            var newGradeIds = dto.GradeIds.Distinct().ToList();

            var currentGradeIds = entity.RegistrationAnouncementGrade
                .Select(x => x.GradeId)
                .ToList();

            var gradesToRemove = entity.RegistrationAnouncementGrade
                .Where(x => !newGradeIds.Contains(x.GradeId))
                .ToList();

            if (gradesToRemove.Any())
            {
               await _unitOfWork.Repository<Domain.Entities.School.RegistrationAnouncements.RegistrationAnouncementGrade>()
                    .DeleteRangeAsync(gradesToRemove);
            }

            var gradesToAddIds = newGradeIds
                .Where(id => !currentGradeIds.Contains(id))
                .ToList();

            var newEntities = gradesToAddIds.Select(id => new Domain.Entities.School.RegistrationAnouncements.RegistrationAnouncementGrade
            {
                RegistrationAnouncementId = entity.Id,
                GradeId = id
            }).ToList();

            if (newEntities.Any())
            {
                await _unitOfWork.Repository<Domain.Entities.School.RegistrationAnouncements.RegistrationAnouncementGrade>()
                    .AddRangeAsync(newEntities);
            }

            await _unitOfWork.Repository<Domain.Entities.School.RegistrationAnouncements.RegistrationAnouncement>()
                .UpdateAsync(entity);

            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            var result = await _mediator.Send(
                new GetRegistrationAnouncementByIdQuery { Id = entity.Id },
                cancellationToken);

            return ResponseResult<RegistrationAnouncementDto>.Success(result.Data, _localizer["UPDATED_SUCCESSFULLY"]);
        }
    }
}
