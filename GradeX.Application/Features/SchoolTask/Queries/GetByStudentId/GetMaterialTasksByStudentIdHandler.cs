using GradeX.Application.Features.SchoolTask.Dtos;

namespace GradeX.Application.Features.SchoolTask.Queries.GetByStudentId
{
    public class GetMaterialTasksByStudentIdHandler(IUnitOfWork _unitOfWork, ICurrentLanguage _currentLanguage, 
        IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<GetMaterialTasksByStudentIdQuery, ResponseResult<GetMaterialTasksByStudentIdResponse>>
    {
        public async Task<ResponseResult<GetMaterialTasksByStudentIdResponse>> Handle(GetMaterialTasksByStudentIdQuery request, CancellationToken cancellationToken)
        {
            var selectedDate = request.Request.TaskDate.Date ;
            var lang = _currentLanguage.Language;

            var query = _unitOfWork.Repository<TaskStudent>()
                .GetAllAsNoTracking(x =>
                     x.StudentId == request.Request.StudentId &&
                     x.SchoolTask.Date.Date == selectedDate)
                .Include(x => x.SchoolTask)
                    .ThenInclude(t => t.Material)
                .Include(x => x.SchoolTask.Attachments)
                .Include(x => x.Attachments);

            var result = await query
                    .GroupBy(x => x.SchoolTask.Material)
                    .Select(g => new StudentMaterialTasksDto
                    {
                        MaterialId = g.Key.Id,
                        MaterialName = lang.Localize(g.Key.Name ?? "", g.Key.NameEn ?? ""),
                        Tasks = g.Select(ts => new GetMaterialTasksByStudentIdDto
                        {
                            TaskId = ts.SchoolTask.Id,
                            TaskStudentId = ts.Id,
                            TaskName = lang.Localize(ts.SchoolTask.NameAr ?? "", ts.SchoolTask.NameEn ?? ""),
                            DeliveryDate = ts.SchoolTask.DeliveryDate,
                            StartPageNumber = ts.SchoolTask.StartPageNumber,
                            EndPageNumber = ts.SchoolTask.EndPageNumber,
                            SubmissionStatus = ts.SubmissionStatus,
                            EvaluationGrade = ts.TaskCorrection.EvaluationGrade,
                            Description = lang.Localize(ts.SchoolTask.DescriptionAr ?? "", ts.SchoolTask.DescriptionEn ?? ""),
                            Date = ts.SchoolTask.Date,
                            TaskAttachments = ts.SchoolTask.Attachments
                                .Select(a => a.FileUrl)
                                .ToList(),

                            SubmissionAttachments = ts.Attachments
                                .Select(a => new TaskSubmissionAttachmentDto
                                {
                                    Id = a.Id,
                                    FileUrl = a.FileUrl
                                }).ToList()
                        }).ToList()
                    })
                    .ToListAsync();

            return ResponseResult<GetMaterialTasksByStudentIdResponse>
                .Success(new GetMaterialTasksByStudentIdResponse()
                { Materials = result }, _localizer["RETRIEVED_SUCCESSFULLY"]);


        }
    }
}
