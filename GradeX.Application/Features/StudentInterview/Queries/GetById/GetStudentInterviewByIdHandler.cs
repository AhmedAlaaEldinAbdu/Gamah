
namespace GradeX.Application.Features.StudentInterviews.Queries.GetById
{
    public class GetStudentInterviewByIdHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer) : IRequestHandler<GetStudentInterviewByIdQuery, ResponseResult<StudentInterviewDto>>
    {


        public async Task<ResponseResult<StudentInterviewDto>> Handle(GetStudentInterviewByIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var entity = await _unitOfWork.Repository<StudentInterview>()
                            .GetAllAsTracking(x => x.Id == request.Id)
                            .Select(x => new StudentInterviewDto
                            {
                                Id = x.Id,
                                NameEn = x.NameEn,
                                NameAr = x.NameAr,
                                StudentName = x.Student.FirstName + " " + x.Student.SecondName + " " + x.Student.ThirdName + " " + x.Student.FourthName,
                                SchoolBranchesId = x.SchoolBranchesId,
                                StartTime = x.StartTime,
                                EndTime = x.EndTime,
                                InterviewDate = x.InterviewDate,
                                StudentId = x.StudentId,
                                Supervisor = x.Supervisor.User.FullName,
                                SupervisorId = x.SupervisorId,

                            })
                            .FirstOrDefaultAsync(cancellationToken);






                if (entity == null)
                    return ResponseResult<StudentInterviewDto>.Error(_localizer["NOT_FOUND"]);


                return ResponseResult<StudentInterviewDto>.Success(entity, _localizer["RETRIEVED_SUCCESSFULLY"]);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }

}