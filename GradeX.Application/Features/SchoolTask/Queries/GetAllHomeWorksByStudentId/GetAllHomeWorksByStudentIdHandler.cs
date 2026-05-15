



using GradeX.Application.Features.SchoolTask.Dtos;
using GradeX.Application.Features.SchoolTask.Queries.GetAllExamsByStudentId;

namespace GradeX.Application.Features.SchoolTask.Queries.GetAllHomeWorksByStudentId
{
    public class GetAllHomeWorksByStudentIdHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<GetAllHomeWorksByStudentIdQuery, ResponseResult<GetAllHomeWorksByStudentIdResponse>>
    {
        public async Task<ResponseResult<GetAllHomeWorksByStudentIdResponse>> Handle(GetAllHomeWorksByStudentIdQuery request, CancellationToken cancellationToken)
        {
            var pagination = new PaginationResultDto();
            var items = _unitOfWork.Repository<TaskStudent>()
                       .GetAllAsTracking(x =>

                            x.StudentId == request.StudentId &&
                            (x.SchoolTask.TaskType == TaskType.HomeWork) &&
                           (request.Request.Date == null ||
                            x.SchoolTask.Date.Date == request.Request.Date.Value.Date) &&

                           (string.IsNullOrEmpty(request.Request.Search)
                           || x.SchoolTask.Material.Name.Contains(request.Request.Search)
                           || x.SchoolTask.Material.NameEn.Contains(request.Request.Search)) &&
                           (!request.Request.EvaluationGrade.HasValue || x.TaskCorrection.EvaluationGrade == request.Request.EvaluationGrade),
                           request.Request.PageIndex,
                           request.Request.PageSize,
                           ref pagination).Select(x => new GetAllHomeWorksByStudentIdDto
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
                               DescriptionEn = x.SchoolTask.DescriptionEn,
                               DescriptionAr = x.SchoolTask.DescriptionAr,
                               SchoolTaskAttachment = x.SchoolTask.Attachments.Select(x=> x.FileUrl).ToList(),
                               TaskSubmissionAttachment = x.Attachments.Select(x=> x.FileUrl).ToList(),
                           }).ToList();

            var response = new GetAllHomeWorksByStudentIdResponse()
            {
                TotalItems = pagination.TotalItems,
                PageIndex = pagination.PageIndex,
                PageSize = pagination.PageSize,
                Exams = items,
                TotalPages = pagination.TotalPages,
            };


            return ResponseResult<GetAllHomeWorksByStudentIdResponse>.Success(response, _localizer["RETRIEVED_SUCCESSFULLY"]);
        }
    }
}
