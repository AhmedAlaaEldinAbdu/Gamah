using GradeX.Application.Features.Leaves.Queries.GetById;
using GradeX.Application.Helpers.UploadHelper;
using GradeX.Domain.Entities.Leaves;
using Microsoft.AspNetCore.Hosting;

namespace GradeX.Application.Features.Leaves.Commands.Update
{
    public class UpdateLeaveHandler(IUnitOfWork _unitOfWork, IMapper _mapper, IMediator _mediator,IWebHostEnvironment _hosting) : IRequestHandler<UpdateLeaveCommand, Ardalis.Result.Result<LeaveDto>>
    {


        public async Task<Ardalis.Result.Result<LeaveDto>> Handle(UpdateLeaveCommand request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.Repository<Leave>().GetByIdAsync(request.Id);

            if (entity == null)
                return Ardalis.Result.Result.Error("NOT_FOUND");

            _mapper.Map(request.Dto, entity);
           

            if (request.Dto.File != null)
            {

                var path = await Upload.UploadFileSmartAsync(
                 request.Dto.File, _hosting, "Leaves/" + Guid.NewGuid() + "Attachments");

                if (path == "نوع الملف غير مسموح." || path == "حجم الملف كبير." || path == "الملف فارغ.")
                {
                    return Ardalis.Result.Result.Error(path);
                }
                entity.FilePath = path;
                if (request.Dto.FileName == null)
                {
                    entity.FileName = request.Dto.File.FileName;
                }


            }


            await _unitOfWork.Repository<Leave>().UpdateAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            var dto = _mediator.Send(new GetLeaveByIdQuery { Id = entity.Id });

            return Ardalis.Result.Result.Success(dto.Result, "UPDATED_SUCCESSFULLY");

        }
    }

}