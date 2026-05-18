using GradeX.Application.Features.DailyReport.Dtos;

namespace GradeX.Application.Features.DailyReport.Queries.GetDailyReportByStudentId
{
    public class GetDailyReportByStudentIdHandler(IUnitOfWork _unitOfWork, ICurrentUser _currentUser) :
        IRequestHandler<GetDailyReportByStudentIdQuery, ResponseResult<GetAllDailyReportByStudentIdDto>>
    {
        public async Task<ResponseResult<GetAllDailyReportByStudentIdDto>> Handle(
            GetDailyReportByStudentIdQuery request,
            CancellationToken cancellationToken)
        {
            var pagination = new PaginationResultDto();
            var userId = _currentUser.Id.ToString();

            var parent = await _unitOfWork.Repository<Domain.Entities.Parents.Parent>()
                .GetAllAsNoTracking(x => x.UserId == userId)
                .FirstOrDefaultAsync();

            if (parent == null) 
                return ResponseResult<GetAllDailyReportByStudentIdDto>.Error("Parent_NOT_FOUND");

                var reports = await _unitOfWork.Repository<DailyReportStudent>()
                .GetAllAsNoTracking(x => x.StudentId == request.StudentId &&
                (request.StartDate == null || x.Created.Date >= request.StartDate.Value.Date) &&
                (request.EndDate == null || x.Created.Date <= request.EndDate.Value.Date),
                request.PageIndex, request.PageSize, ref pagination)
                .Select(x => new DailyReportByStudentIdDto
                {
                    DailyReportId = x.DailyReportId,
                    ReportNumber = x.DailyReport.ReportNumber,
                    AcademicLevel = x.DailyReport.AcademicLevel,
                    BehaviorLevel = x.DailyReport.BehaviorLevel,
                    HealthLevel = x.DailyReport.HealthLevel,
                    CreatedOn = x.DailyReport.Created
                })
                .ToListAsync();

            if (reports == null)
            {
                return ResponseResult<GetAllDailyReportByStudentIdDto>.Error("DAILY_REPORT_NOT_FOUND");
            }

            var response = new GetAllDailyReportByStudentIdDto
            {
                DailyReportByStudentIdDto = reports,
                TotalItems = pagination.TotalItems,
                TotalPages = pagination.TotalPages,
                PageIndex = pagination.PageIndex,
                PageSize = pagination.PageSize
            };

            return ResponseResult<GetAllDailyReportByStudentIdDto>.Success(response, "RETRIEVED_SUCCESSFULLY");
        }
    }
}