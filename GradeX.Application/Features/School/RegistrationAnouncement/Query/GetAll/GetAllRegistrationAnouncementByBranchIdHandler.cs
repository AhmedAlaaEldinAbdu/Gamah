namespace GradeX.Application.Features.School.RegistrationAnouncement.Query.GetAll
{
    public class GetAllRegistrationAnouncementByBranchIdHandler(
    IUnitOfWork _unitOfWork,
    IStringLocalizer<SharedResource> _localizer,
    ICurrentLanguage _currentLanguage)
    : IRequestHandler<GetAllRegistrationAnouncementByBranchIdQuery, ResponseResult<GetAllRegistrationAnouncementDto>>
    {
        public async Task<ResponseResult<GetAllRegistrationAnouncementDto>> Handle(
            GetAllRegistrationAnouncementByBranchIdQuery request,
            CancellationToken cancellationToken)
        {
            var pagination = new PaginationResultDto();
            var lang = _currentLanguage.Language;

            var query = _unitOfWork.Repository<Domain.Entities.School.RegistrationAnouncements.RegistrationAnouncement>()
                .GetAllAsTracking(x =>
                    x.schoolBranchId == request.SchoolBranchId && 
                    (!request.StartDate.HasValue || x.StartDate.Date >= request.StartDate.Value.Date) && 
                    (!request.EndDate.HasValue || x.EndDate.Date <= request.EndDate.Value.Date) &&
                    (!request.Status.HasValue || x.RegistrationAnouncementStatus == request.Status)
                    , request.PageIndex, request.PageSize, ref pagination);

            var term = request.GradeName?.Trim();

            if (!string.IsNullOrWhiteSpace(term))
            {
                if (lang == AppLanguage.Arabic)
                {
                    query = query.Where(x =>
                        x.RegistrationAnouncementGrade.Any(g =>
                            EF.Functions.Like(g.Grade.NameAr ?? "", $"%{term}%")
                        ));
                }
                else
                {
                    query = query.Where(x =>
                        x.RegistrationAnouncementGrade.Any(g =>
                            EF.Functions.Like(g.Grade.NameEn ?? "", $"%{term}%")
                        ));
                }
            }

            var items = query
                .Select(x => new RegistrationAnouncementDto
                {
                    Id = x.Id,
                    SchoolBranchId = x.schoolBranchId,
                    StartDate = x.StartDate,
                    EndDate = x.EndDate,
                    RegistrationAnouncementStatus = x.RegistrationAnouncementStatus,

                    GradeIds = x.RegistrationAnouncementGrade
                        .Select(g => g.GradeId)
                        .ToList()
                })
                .ToList();

            if (!items.Any())
                return ResponseResult<GetAllRegistrationAnouncementDto>
                    .Success(null, _localizer["RETRIEVED_SUCCESSFULLY"]);

            var response = new GetAllRegistrationAnouncementDto
            {
                RegistrationAnouncementDto = items,
                TotalItems = pagination.TotalItems,
                TotalPages = pagination.TotalPages,
                PageIndex = pagination.PageIndex,
                PageSize = pagination.PageSize
            };

            return ResponseResult<GetAllRegistrationAnouncementDto>
                .Success(response, _localizer["RETRIEVED_SUCCESSFULLY"]);
        }
    }
}
