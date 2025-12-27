
namespace GradeX.Application.Features.SchoolTasks.Queries.GetById
{
    public class GetSchoolTaskByIdHandler(IUnitOfWork _unitOfWork) : IRequestHandler<GetSchoolTaskByIdQuery, ResponseResult<SchoolTaskDto>>
    {


        public async Task<ResponseResult<SchoolTaskDto>> Handle(GetSchoolTaskByIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var entity = await _unitOfWork.Repository<SchoolTask>()
                            .GetAllAsTracking(x => x.Id == request.Id)
                            .Select(x => new SchoolTaskDto
                            {
                                Id = x.Id,

                            })
                            .FirstOrDefaultAsync(cancellationToken);






                if (entity == null)
                    return ResponseResult<SchoolTaskDto>.Error("NOT_FOUND");


                return ResponseResult<SchoolTaskDto>.Success(entity, "RETRIEVED_SUCCESSFULLY");
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }

}