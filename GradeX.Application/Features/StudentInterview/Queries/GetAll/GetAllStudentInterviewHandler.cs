
namespace GradeX.Application.Features.StudentInterviews.Queries.GetAll
{
    public class GetAllStudentInterviewHandler(IUnitOfWork _unitOfWork) : IRequestHandler<GetAllStudentInterviewsQuery, ResponseResult<GetAllStudentInterviewDto>>
    {


        public async Task<ResponseResult<GetAllStudentInterviewDto>> Handle(GetAllStudentInterviewsQuery request, CancellationToken cancellationToken)
        {
            var pagination = new PaginationResultDto();

            var items = _unitOfWork.Repository<StudentInterview>()
                       .GetAllAsTracking(request.PageIndex, request.PageSize, ref pagination)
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
                return ResponseResult<GetAllStudentInterviewDto>.Error("NOT_FOUND");


            var response = new GetAllStudentInterviewDto
            {
                StudentInterviewDto = items,
                TotalItems = pagination.TotalItems,
                TotalPages = pagination.TotalPages,
                PageIndex = pagination.PageIndex,
                PageSize = pagination.PageSize
            };

            return ResponseResult<GetAllStudentInterviewDto>.Success(response, "RETRIEVED_SUCCESSFULLY");
        }
    }

}