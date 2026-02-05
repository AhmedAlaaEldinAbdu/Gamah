
namespace GradeX.Application.Features.StudentInterviews.Queries.GetById
{
    public class GetStudentInterviewByIdHandler(IUnitOfWork _unitOfWork) : IRequestHandler<GetStudentInterviewByIdQuery, ResponseResult<StudentInterviewDto>>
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

                            })
                            .FirstOrDefaultAsync(cancellationToken);






                if (entity == null)
                    return ResponseResult<StudentInterviewDto>.Error("NOT_FOUND");


                return ResponseResult<StudentInterviewDto>.Success(entity, "RETRIEVED_SUCCESSFULLY");
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }

}