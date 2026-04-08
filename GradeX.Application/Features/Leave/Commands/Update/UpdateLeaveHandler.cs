using GradeX.Application.Features.Leaves.Queries.GetById;

namespace GradeX.Application.Features.Leaves.Commands.Update
{
    public class UpdateLeaveHandler(
        IUnitOfWork _unitOfWork, IMapper _mapper, IMediator _mediator, IUploadService _uploadService,
        IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<UpdateLeaveCommand, Ardalis.Result.Result<LeaveDto>>
    {
        public async Task<Ardalis.Result.Result<LeaveDto>> Handle(UpdateLeaveCommand request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.Repository<Leave>().GetByIdAsync(request.Id);

            if (entity == null)
                return Ardalis.Result.Result.Error(_localizer["NOT_FOUND"]);

            _mapper.Map(request.Dto, entity);


            if (request.Dto.File != null)
            {
                var path = await _uploadService.UploadFileSmartAsync(
                 request.Dto.File, "Leaves/" + Guid.NewGuid() + "Attachments");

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

            return Ardalis.Result.Result.Success(dto.Result, _localizer["UPDATED_SUCCESSFULLY"]);

        }
    }
}