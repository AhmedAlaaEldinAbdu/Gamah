using GradeX.Application.Features.StudentHomework.Dto;

namespace GradeX.Application.Features.StudentHomework.Query.GetById
{
    public class GetStudentHomeworkByIdHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer) : IRequestHandler<GetStudentHomeworkByIdQuery, ResponseResult<StudentHomeworkDto>>
    {
        public async Task<ResponseResult<StudentHomeworkDto>> Handle(GetStudentHomeworkByIdQuery request, CancellationToken cancellationToken)
        {
            var lang = request.Language?.ToLower() ?? "ar";
            var entity = _unitOfWork.Repository<Domain.Entities.Students.StudentHomework.StudentHomework>()
                     .GetAllAsTracking(x => x.Id == request.Id)
                     .Select(x => new StudentHomeworkDto()
                     {
                         Id = x.Id,
                         CreatedOn = x.Created,
                         MaterialId = x.MaterialId,
                         MaterialName = lang == "en" ? x.Material.NameEn ?? "" : x.Material.Name ?? "",
                         StudentId = x.StudentId,
                         SchoolBrancheId = x.SchoolBrancheId,

                         Attachments = x.Attachments.Select(x => new StudentHomeworkAttachmentDto()
                         {
                             FileName = x.FileName,
                             FileUrl = x.FileUrl,
                         }).ToList()
                     })
                     .FirstOrDefault();

            return ResponseResult<StudentHomeworkDto>.Success(entity, _localizer["RETRIEVED_SUCCESSFULLY"]);

        }
    }
}
