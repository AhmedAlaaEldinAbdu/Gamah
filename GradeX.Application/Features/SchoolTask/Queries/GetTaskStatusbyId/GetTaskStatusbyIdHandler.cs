
namespace GradeX.Application.Features.SchoolTasks.Queries.GetById
{
    public class GetTaskStatusbyIdHandler
        (IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<GetTaskStatusbyIdQuery, ResponseResult<GetTaskStatusbyIdDto>>
    {
        public async Task<ResponseResult<GetTaskStatusbyIdDto>> Handle(GetTaskStatusbyIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var pagination = new PaginationResultDto();

                var items = await _unitOfWork.Repository<TaskStudent>()
                  .GetAllAsTracking(x =>
                        x.SchoolTaskId == request.Id &&
                        (string.IsNullOrEmpty(request.StudentName) ||
                            x.Student.FirstName.Contains(request.StudentName) ||
                             x.Student.SecondName.Contains(request.StudentName) ||
                             x.Student.ThirdName.Contains(request.StudentName) ||
                            x.Student.FourthName.Contains(request.StudentName)) &&
                        (!request.SubmissionStatus.HasValue ||
                            x.SubmissionStatus == request.SubmissionStatus),
                        request.PageIndex,
                        request.PageSize,
        ref pagination).Select(x => new GetTaskStatusDto
                            {
                                Id = x.SchoolTaskId,
                                TaskStudentId= x.Id,
                                StudentId= x.StudentId,
                                StudentName=x.Student.FirstName+" "+ x.Student.SecondName + " " + x.Student.ThirdName + " " + x.Student.FourthName,
                                SubmissionStatus=x.SubmissionStatus

                            })
                            .ToListAsync(cancellationToken);





                if (!items.Any())
                    return ResponseResult<GetTaskStatusbyIdDto>.Error(_localizer["NOT_FOUND"]);


                var response = new GetTaskStatusbyIdDto
                {
                    GetTaskStatusDto = items,
                    TotalItems = pagination.TotalItems,
                    TotalPages = pagination.TotalPages,
                    PageIndex = pagination.PageIndex,
                    PageSize = pagination.PageSize,
                    TotalTaskNumber=pagination.TotalItems,
                    CorrectTaskNumber=await _unitOfWork.Repository<TaskStudent>().CountAsync(x=>x.SchoolTaskId==request.Id&&x.SubmissionStatus== SubmissionStatus.Corrected),

                };

                return ResponseResult<GetTaskStatusbyIdDto>.Success(response, _localizer["RETRIEVED_SUCCESSFULLY"]);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }

}