

using GradeX.Application.Features.Student.StudentReminder.Dto;
using GradeX.Application.Features.Student.StudentReminder.Query.GetByStudentId;
using GradeX.Application.Features.StudentHomework.Dto;

namespace GradeX.Application.Features.Student.StudentHomework.Query.GetByStudentId
{
    public class GetStudentHomeworkByStudentIdHandler(IUnitOfWork _unitOfWork) :
        IRequestHandler<GetStudentHomeworkByStudentIdQuery, ResponseResult<GetStudentHomeworkByStudentIdResponse>>
    {
        public async Task<ResponseResult<GetStudentHomeworkByStudentIdResponse>> Handle(GetStudentHomeworkByStudentIdQuery request, CancellationToken cancellationToken)
        {
            var lang = request.Language?.ToLower() ?? "ar";
            var list = _unitOfWork.Repository<Domain.Entities.Students.StudentHomework.StudentHomework>()
                     .GetAllAsTracking(x => x.StudentId == request.StudentId)
                     .Select(x => new StudentHomeworkDto()
                     {
                         Id = x.Id,
                         CreatedOn = x.Created,
                         MaterialId = x.MaterialId,
                         MaterialName = lang == "en" ? x.Material.NameEn ?? "" : x.Material.Name ?? "",
                         StudentId = request.StudentId,
                         SchoolBrancheId = x.SchoolBrancheId,
                         
                         Attachments = x.Attachments.Select(x => new StudentHomeworkAttachmentDto()
                         {
                             FileName = x.FileName,
                             FileUrl = x.FileUrl,
                         }).ToList()
                     })
                     .ToList();

            return ResponseResult<GetStudentHomeworkByStudentIdResponse>.Success(new GetStudentHomeworkByStudentIdResponse() { StudentHomeworks = list }, "RETRIEVED_SUCCESSFULLY");
        }
    }
}
