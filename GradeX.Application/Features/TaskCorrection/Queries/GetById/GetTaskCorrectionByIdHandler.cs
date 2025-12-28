
namespace GradeX.Application.Features.TaskCorrections.Queries.GetById
{
    public class GetTaskCorrectionByIdHandler(IUnitOfWork _unitOfWork) : IRequestHandler<GetTaskCorrectionByIdQuery, ResponseResult<TaskCorrectionDto>>
    {


        public async Task<ResponseResult<TaskCorrectionDto>> Handle(GetTaskCorrectionByIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var entity = await _unitOfWork.Repository<TaskCorrection>()
                            .GetAllAsTracking(x => x.TaskStudentId == request.TaskStudentId)
                            .Select(x => new TaskCorrectionDto
                            {
                                Id = x.Id,
                                StudentScore=x.StudentScore,
                                TaskStudentId=x.TaskStudentId,
                                MaxScore=x.MaxScore,
                                CorrectionType=x.CorrectionType,
                                EvaluationGrade=x.EvaluationGrade,
                                Feedback=x.Feedback,
                                AttachmentUrl=x.Attachments.Select(x=>x.FileUrl).ToList()

                            })
                            .FirstOrDefaultAsync(cancellationToken);






                if (entity == null)
                    return ResponseResult<TaskCorrectionDto>.Error("NOT_FOUND");


                return ResponseResult<TaskCorrectionDto>.Success(entity, "RETRIEVED_SUCCESSFULLY");
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }

}