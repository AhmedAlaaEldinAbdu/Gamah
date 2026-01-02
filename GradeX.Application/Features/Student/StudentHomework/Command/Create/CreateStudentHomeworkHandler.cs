

using GradeX.Application.Features.Leaves.Queries.GetById;
using GradeX.Application.Features.Student.StudentHomework.Query.GetById;
using GradeX.Application.Features.StudentHomework.Dto;
using GradeX.Application.Helpers.UploadHelper;
using Microsoft.AspNetCore.Hosting;

namespace GradeX.Application.Features.StudentHomework.Command.Create
{
    public class CreateStudentHomeworkHandler(IUnitOfWork _unitOfWork, IWebHostEnvironment _hosting , IMediator _mediator) : 
        IRequestHandler<CreateStudentHomeworkCommand, ResponseResult<StudentHomeworkDto>>
    {
        public async Task<ResponseResult<StudentHomeworkDto>> Handle(CreateStudentHomeworkCommand request, CancellationToken cancellationToken)
        {
            var entity = new Domain.Entities.Students.StudentHomework.StudentHomework();
            entity.StudentId = request.Dto.StudentId;
            entity.SchoolBrancheId = request.Dto.SchoolBrancheId;
            entity.MaterialId = request.Dto.MaterialId;

            if(request.Dto.Attachments != null)
            {
                foreach(var attachment in request.Dto.Attachments)
                {
                    var path = await Upload.UploadFileSmartAsync(
                    attachment, _hosting, "StudentHomework/" + Guid.NewGuid() + "Attachments");

                    if (path == "نوع الملف غير مسموح." || path == "حجم الملف كبير." || path == "الملف فارغ.")
                    {
                        return ResponseResult<StudentHomeworkDto>.Error(path);
                    }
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

            return ResponseResult<StudentHomeworkDto>.Success(dto.Data, "ADDED_SUCCESSFULY");
        }
    }
}
