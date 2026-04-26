namespace GradeX.Application.Features.School.RegistrationAnouncement.Query.GetById
{
    public class GetRegistrationAnouncementByIdHandler(
        IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<GetRegistrationAnouncementByIdQuery, ResponseResult<RegistrationAnouncementDto>>
    {
        public async Task<ResponseResult<RegistrationAnouncementDto>> Handle(GetRegistrationAnouncementByIdQuery request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.Repository<Domain.Entities.School.RegistrationAnouncements.RegistrationAnouncement>()
                .GetAllAsTracking(rn => rn.Id == request.Id)
                .Select(r => new RegistrationAnouncementDto
                {
                    Id = r.Id,
                    StartDate = r.StartDate,
                    EndDate = r.EndDate,
                    SchoolBranchId = r.schoolBranchId,
                    GradeIds = r.RegistrationAnouncementGrade.Select(g => g.GradeId).ToList(),
                    RegistrationAnouncementStatus = r.RegistrationAnouncementStatus
                }).FirstOrDefaultAsync(cancellationToken);

            if (entity == null)
                return ResponseResult<RegistrationAnouncementDto>.Error(_localizer["NOT_FOUND"]);

            return ResponseResult<RegistrationAnouncementDto>.Success(entity, _localizer["RETRIEVED_SUCCESSFULLY"]);
        }
    }
}
