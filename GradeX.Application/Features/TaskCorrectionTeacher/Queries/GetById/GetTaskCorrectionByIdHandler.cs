
using GradeX.Application.Common.Response.Exceptions;

namespace GradeX.Application.Features.TaskCorrections.Queries.GetById
{
    public class GetTaskCorrectionByIdTeacherHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer) : IRequestHandler<GetTaskCorrectionByIdTeacherQuery, TeacherResponseResult<TaskCorrectionDto>>
    {


        public async Task<TeacherResponseResult<TaskCorrectionDto>> Handle(GetTaskCorrectionByIdTeacherQuery request, CancellationToken cancellationToken)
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
                    throw new NotFoundException(_localizer["NOT_FOUND"]);


                return TeacherResponseResult<TaskCorrectionDto>.Success(entity, "RETRIEVED_SUCCESSFULLY");
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }

}