using GradeX.Application.Features.SchoolTask.Dtos;

namespace GradeX.Application.Features.SchoolTask.Queries.GetAllExamsByStudentId
{
    public class GetAllExamsByStudentIdHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<GetAllExamsByStudentIdQuery, ResponseResult<GetAllExamsByStudentIdResponse>>
    {
        public async Task<ResponseResult<GetAllExamsByStudentIdResponse>> Handle(GetAllExamsByStudentIdQuery request, CancellationToken cancellationToken)
        {
            var pagination = new PaginationResultDto();
            var items = _unitOfWork.Repository<TaskStudent>()
                       .GetAllAsTracking(x =>

                            x.StudentId == request.StudentId &&
                            (x.SchoolTask.TaskType == TaskType.MonthlyExam || x.SchoolTask.TaskType == TaskType.Quiz || x.SchoolTask.TaskType == TaskType.MidTermExam) &&
                           (request.Request.Date == null ||
                            x.SchoolTask.Date.Date == request.Request.Date.Value.Date) &&

                           (string.IsNullOrEmpty(request.Request.Search)
                           || x.SchoolTask.Material.Name.Contains(request.Request.Search)
                           || x.SchoolTask.Material.NameEn.Contains(request.Request.Search)) &&
                           (!request.Request.TaskType.HasValue || x.SchoolTask.TaskType == (TaskType)request.Request.TaskType )&&
                           (!request.Request.EvaluationGrade.HasValue || x.TaskCorrection.EvaluationGrade == request.Request.EvaluationGrade),
                           request.Request.PageIndex,
                           request.Request.PageSize,
                           ref pagination).Select(x => new GetAllExamsByStudentIdDto
                           {
                               NameAr = x.SchoolTask.NameAr,
                               NameEn = x.SchoolTask.NameEn,
                               CorrectionType = x.TaskCorrection.CorrectionType,
                               Date = x.SchoolTask.Date,
                               DeliveryDate = x.SchoolTask.DeliveryDate,
                               EvaluationGrade = x.TaskCorrection.EvaluationGrade,
                               MaterialId = x.SchoolTask.MaterialId,
                               MaterialNameAr = x.SchoolTask.Material.Name,
                               MaterialNameEn = x.SchoolTask.Material.NameEn,
                               MaxScore = x.TaskCorrection.MaxScore,
                               StudentScore = x.TaskCorrection.MaxScore,
                               TaskType = x.SchoolTask.TaskType,
                           }).ToList();

            var response = new GetAllExamsByStudentIdResponse()
            {
                TotalItems = pagination.TotalItems,
                PageIndex = pagination.PageIndex,
                PageSize = pagination.PageSize,
                Exams = items,
                TotalPages = pagination.TotalPages,
            };


            return ResponseResult<GetAllExamsByStudentIdResponse>.Success(response, _localizer["RETRIEVED_SUCCESSFULLY"]);
        }
    }
}
