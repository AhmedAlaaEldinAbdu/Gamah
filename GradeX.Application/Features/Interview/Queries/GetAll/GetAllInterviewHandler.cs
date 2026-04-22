
namespace GradeX.Application.Features.Interviews.Queries.GetAll
{
    public class GetAllInterviewHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<GetAllInterviewsQuery, ResponseResult<GetAllInterviewDto>>
    {
        public async Task<ResponseResult<GetAllInterviewDto>> Handle(GetAllInterviewsQuery request, CancellationToken cancellationToken)
        {
            var pagination = new PaginationResultDto();

            var items = _unitOfWork.Repository<Interview>()
                       .GetAllAsTracking(x=>     // بحث باسم المعلم
                    (string.IsNullOrEmpty(request.TeacherName) ||
                        x.Teacher.User.FullName.Contains(request.TeacherName)) &&
                    // بحث باسم المشرف
                    (string.IsNullOrEmpty(request.SupervisorName) ||
                        x.Supervisor.User.FullName.Contains(request.SupervisorName)) &&
                          (request.Date == null || x.InterviewDate.Date.Day == request.Date.Value.Day) &&

                    // بحث بشهر + سنة
                    (request.Month == null || x.InterviewDate.Month == request.Month) &&
                      x.SchoolBranchesId==request.SchoolBranchesId &&
                    (request.Year == null || x.InterviewDate.Year == request.Year))
                      .Select(x => new InterviewDto
                      {
                          Id = x.Id,
                          NameAr = x.NameAr ?? "",
                          NameEn = x.NameEn ?? "",
                          SchoolBranchesId = x.SchoolBranchesId,
                          SupervisorId = x.SupervisorId,
                          SupervisorName = x.Supervisor.User.FullName,
                          TeacherId = x.TeacherId,
                          TeacherName = x.Teacher.User.FullName,
                          JobAdvertisementId = x.JobAdvertisementId,
                          JobAdvertisementName = x.JobAdvertisement.Name,
                          InterviewDate = x.InterviewDate,
                          StartTime = x.StartTime,
                          EndTime = x.EndTime,
                          InterViewType = x.InterViewType,
                          IsConfirmed=x.IsConfirmed,
                      })
                        .ToList();



            if (!items.Any())
                return ResponseResult<GetAllInterviewDto>.Error(_localizer["NOT_FOUND"]);


            var response = new GetAllInterviewDto
            {
                InterviewDto = items,
                TotalItems = pagination.TotalItems,
                TotalPages = pagination.TotalPages,
                PageIndex = pagination.PageIndex,
                PageSize = pagination.PageSize
            };

            return ResponseResult<GetAllInterviewDto>.Success(response, _localizer["RETRIEVED_SUCCESSFULLY"]);
        }
    }

}