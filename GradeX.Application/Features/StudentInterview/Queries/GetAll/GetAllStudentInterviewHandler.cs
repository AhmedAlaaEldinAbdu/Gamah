
namespace GradeX.Application.Features.StudentInterviews.Queries.GetAll
{
    public class GetAllStudentInterviewHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer) : IRequestHandler<GetAllStudentInterviewsQuery, ResponseResult<GetAllStudentInterviewDto>>
    {


        public async Task<ResponseResult<GetAllStudentInterviewDto>> Handle(GetAllStudentInterviewsQuery request, CancellationToken cancellationToken)
        {
            var pagination = new PaginationResultDto();

            var items = _unitOfWork.Repository<StudentInterview>()
                       .GetAllAsTracking(x=>x.SchoolBranchesId==request.schoolBranchId&&
                        (!request.GradeId.HasValue || x.Student.GradeId == request.GradeId)

     
        && (!request.Date.HasValue || x.InterviewDate.Date == request.Date.Value.Date)

        // ✅ فلتر الاسم
        && (string.IsNullOrWhiteSpace(request.StudentName)
            || x.Student.FirstName.Contains(request.StudentName)
            || x.Student.SecondName.Contains(request.StudentName)
            || x.Student.ThirdName.Contains(request.StudentName)
            || x.Student.FourthName.Contains(request.StudentName)
        )

                , request.PageIndex, request.PageSize, ref pagination)
                      .Select(x => new StudentInterviewDto
                      {
                          Id = x.Id,
                          NameEn = x.NameEn,
                          NameAr = x.NameAr,
                          StudentName=x.Student.FirstName+" "+ x.Student.SecondName + " " + x.Student.ThirdName + " " +x.Student.FourthName,
                          SchoolBranchesId=x.SchoolBranchesId,
                          StartTime=x.StartTime,
                          EndTime=x.EndTime,
                          InterviewDate=x.InterviewDate,
                          StudentId=x.StudentId,
                          Supervisor=x.Supervisor.User.FullName,
                          SupervisorId=x.SupervisorId,

                      })
                        .ToList();



            if (!items.Any())
                return ResponseResult<GetAllStudentInterviewDto>.Error(_localizer["NOT_FOUND"]);


            var response = new GetAllStudentInterviewDto
            {
                StudentInterviewDto = items,
                TotalItems = pagination.TotalItems,
                TotalPages = pagination.TotalPages,
                PageIndex = pagination.PageIndex,
                PageSize = pagination.PageSize
            };

            return ResponseResult<GetAllStudentInterviewDto>.Success(response, _localizer["RETRIEVED_SUCCESSFULLY"]);
        }
    }

}