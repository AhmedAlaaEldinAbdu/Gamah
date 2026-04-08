using GradeX.Application.Features.StudentHomework.Dto;
using GradeX.Application.Features.StudentHomework.Query.GetById;

namespace GradeX.Application.Features.StudentHomework.Command.Create
{
    public class CreateStudentHomeworkHandler(
        IUnitOfWork _unitOfWork, IUploadService _uploadService, IMediator _mediator, IStringLocalizer<SharedResource> _localizer) :
        IRequestHandler<CreateStudentHomeworkCommand, ResponseResult<StudentHomeworkDto>>
    {
        public async Task<ResponseResult<StudentHomeworkDto>> Handle(CreateStudentHomeworkCommand request, CancellationToken cancellationToken)
        {
            var entity = new Domain.Entities.Students.StudentHomework.StudentHomework();
            entity.StudentId = request.Dto.StudentId;
            entity.SchoolBrancheId = request.Dto.SchoolBrancheId;
            entity.MaterialId = request.Dto.MaterialId;

            if (request.Dto.Attachments != null)
            {
                foreach (var attachment in request.Dto.Attachments)
                {
                    var path = await _uploadService.UploadFileSmartAsync(
                    attachment, "StudentHomework/" + Guid.NewGuid() + "Attachments");

                    entity.Attachments.Add(new Domain.Entities.Students.StudentHomework.StudentHomeworkAttachment()
                    {
                        FileName = attachment.FileName,
                        FileUrl = path,
                    });
                }
            }

            await _unitOfWork.Repository<Domain.Entities.Students.StudentHomework.StudentHomework>().AddAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            var dto = await _mediator.Send(new GetStudentHomeworkByIdQuery { Id = entity.Id });

            return ResponseResult<StudentHomeworkDto>.Success(dto.Data, _localizer["ADDED_SUCCESSFULY"]);
        }
    }
}
