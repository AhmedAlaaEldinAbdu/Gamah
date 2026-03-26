
using GradeX.Application.Features.StudentHomework.Dto;

namespace GradeX.Application.Features.StudentHomework.Query.GetByStudentId
{
    public class GetStudentHomeworkByStudentIdHandler(
        IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer, ICurrentLanguage _currentLanguage) :
        IRequestHandler<GetStudentHomeworkByStudentIdQuery, ResponseResult<GetStudentHomeworkByStudentIdResponse>>
    {
        public async Task<ResponseResult<GetStudentHomeworkByStudentIdResponse>> Handle(GetStudentHomeworkByStudentIdQuery request, CancellationToken cancellationToken)
        {
            var lang = _currentLanguage.Language;
            var list = _unitOfWork.Repository<Domain.Entities.Students.StudentHomework.StudentHomework>()
                     .GetAllAsTracking(x => x.StudentId == request.StudentId)
                     .Select(x => new StudentHomeworkDto()
                     {
                         Id = x.Id,
                         CreatedOn = x.Created,
                         MaterialId = x.MaterialId,
                         MaterialName = lang.Localize(x.Material.Name ?? "", x.Material.NameEn ?? ""),
                         StudentId = request.StudentId,
                         SchoolBrancheId = x.SchoolBrancheId,
                         
                         Attachments = x.Attachments.Select(x => new StudentHomeworkAttachmentDto()
                         {
                             FileName = x.FileName,
                             FileUrl = x.FileUrl,
                         }).ToList()
                     })
                     .ToList();

            return ResponseResult<GetStudentHomeworkByStudentIdResponse>.Success(new GetStudentHomeworkByStudentIdResponse() { StudentHomeworks = list }, _localizer["RETRIEVED_SUCCESSFULLY"]);
        }
    }
}
