
namespace GradeX.Application.Features.TaskStudents.Queries.GetById
{
    public class GetTaskStudentByIdHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<GetTaskStudentByIdQuery, ResponseResult<TaskStudentDto>>
    {


        public async Task<ResponseResult<TaskStudentDto>> Handle(GetTaskStudentByIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var entity = await _unitOfWork.Repository<TaskStudent>()
                            .GetAllAsTracking(x => x.Id == request.Id)
                            .Select(x => new TaskStudentDto
                            {
                                Id = x.Id,
                                SubmissionStatus = x.SubmissionStatus,
                                AttachmentUrl=x.Attachments.Select(x => x.FileUrl).ToList(),

                            })
                            .FirstOrDefaultAsync(cancellationToken);






                if (entity == null)
                    return ResponseResult<TaskStudentDto>.Error(_localizer["NOT_FOUND"]);


                return ResponseResult<TaskStudentDto>.Success(entity, _localizer["RETRIEVED_SUCCESSFULLY"]);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }

}