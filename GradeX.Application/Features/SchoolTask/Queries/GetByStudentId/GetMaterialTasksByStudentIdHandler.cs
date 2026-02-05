


using GradeX.Application.Features.SchoolTask.Dtos;

namespace GradeX.Application.Features.SchoolTask.Queries.GetByStudentId
{
    public class GetMaterialTasksByStudentIdHandler(IUnitOfWork _unitOfWork)
        : IRequestHandler<GetMaterialTasksByStudentIdQuery, ResponseResult<GetMaterialTasksByStudentIdResponse>>
    {
        public async Task<ResponseResult<GetMaterialTasksByStudentIdResponse>> Handle(GetMaterialTasksByStudentIdQuery request, CancellationToken cancellationToken)
        {
            var selectedDate = request.Request.TaskDate.Date ;
            var lang = request.Request.Language?.ToLower() ?? "ar";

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
                        MaterialName = lang == "en" ? g.Key.NameEn : g.Key.Name,
                        Tasks = g.Select(ts => new GetMaterialTasksByStudentIdDto
                        {
                            TaskId = ts.SchoolTask.Id,
                            TaskStudentId = ts.Id,
                            TaskName = lang == "en" ? ts.SchoolTask.NameEn ??"" : ts.SchoolTask.NameAr ??"",
                            DeliveryDate = ts.SchoolTask.DeliveryDate,
                            StartPageNumber = ts.SchoolTask.StartPageNumber,
                            EndPageNumber = ts.SchoolTask.EndPageNumber,
                            SubmissionStatus = ts.SubmissionStatus,
                            Description = lang == "en"? ts.SchoolTask.DescriptionEn ??"": ts.SchoolTask.DescriptionAr ?? "",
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

            return ResponseResult<GetMaterialTasksByStudentIdResponse>.Success(new GetMaterialTasksByStudentIdResponse() { Materials = result }, "RETRIEVED_SUCCESSFULLY");


        }
    }
}
