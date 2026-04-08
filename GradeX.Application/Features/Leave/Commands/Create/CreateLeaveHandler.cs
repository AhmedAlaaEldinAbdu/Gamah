using GradeX.Application.Features.Leaves.Queries.GetById;

namespace GradeX.Application.Features.Leaves.Commands.Create

{
    public class CreateLeaveHandler(
        IUnitOfWork _unitOfWork, IMapper _mapper, IMediator _mediator, IUploadService _uploadService,
        IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<CreateLeaveCommand, Ardalis.Result.Result<LeaveDto>>
    {
        public async Task<Ardalis.Result.Result<LeaveDto>> Handle(CreateLeaveCommand request, CancellationToken cancellationToken)
        {
            var entity = _mapper.Map<Leave>(request.Dto);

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


            await _unitOfWork.Repository<Leave>().AddAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            var dto = _mediator.Send(new GetLeaveByIdQuery { Id = entity.Id });

            return Ardalis.Result.Result.Success(dto.Result, _localizer["ADDED_SUCCESSFULY"]);
        }
    }
}
