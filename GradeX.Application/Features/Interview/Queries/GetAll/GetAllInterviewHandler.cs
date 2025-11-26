
namespace GradeX.Application.Features.Interviews.Queries.GetAll
{
    public class GetAllInterviewHandler(IUnitOfWork _unitOfWork) : IRequestHandler<GetAllInterviewsQuery, ResponseResult<GetAllInterviewDto>>
    {


        public async Task<ResponseResult<GetAllInterviewDto>> Handle(GetAllInterviewsQuery request, CancellationToken cancellationToken)
        {
            var pagination = new PaginationResultDto();

            var items = _unitOfWork.Repository<Interview>()
                       .GetAllAsTracking(request.PageIndex, request.PageSize, ref pagination)
                      .Select(x => new InterviewDto
                      {
                          Id = x.Id,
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

                      })
                        .ToList();



            if (!items.Any())
                return ResponseResult<GetAllInterviewDto>.Error("NOT_FOUND");


            var response = new GetAllInterviewDto
            {
                InterviewDto = items,
                TotalItems = pagination.TotalItems,
                TotalPages = pagination.TotalPages,
                PageIndex = pagination.PageIndex,
                PageSize = pagination.PageSize
            };

            return ResponseResult<GetAllInterviewDto>.Success(response, "RETRIEVED_SUCCESSFULLY");
        }
    }

}