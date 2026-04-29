
using GradeX.Application.Common.Response.Exceptions;

namespace GradeX.Application.Features.SchoolTasks.Queries.GetById
{
    public class GetTaskStatusbyIdTeacherHandler
        (IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<GetTaskStatusbyIdTeacherQuery, TeacherResponseResult<GetTaskStatusbyIdDto>>
    {
        public async Task<TeacherResponseResult<GetTaskStatusbyIdDto>> Handle(GetTaskStatusbyIdTeacherQuery request, CancellationToken cancellationToken)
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
                    throw new NotFoundException(_localizer["NOT_FOUND"]);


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

                return TeacherResponseResult<GetTaskStatusbyIdDto>.Success(response, _localizer["RETRIEVED_SUCCESSFULLY"]);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }

}