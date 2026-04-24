using GradeX.Application.Features.Classrooms.Queries.GetById;

namespace GradeX.Application.Features.Classrooms.Commands.Update
{
    public class UpdateClassroomHandler(
        IUnitOfWork _unitOfWork, IMapper _mapper, IMediator _mediator, IUploadService _uploadService,
        IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<UpdateClassroomCommand, ResponseResult<ClassroomDto>>
    {
        public async Task<ResponseResult<ClassroomDto>> Handle(UpdateClassroomCommand request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.Repository<Classroom>().GetByIdAsync(request.Id);

            if (entity == null)
                return ResponseResult<ClassroomDto>.Error(_localizer["NOT_FOUND"]);

            _mapper.Map(request.Dto, entity);

            entity.ImagePath = request.ImagePath;
            entity.SchoolBrancheId=request.Dto.schoolBranchId;
            if (request.Dto.Image != null)
            {
                entity.ImagePath = await _uploadService.UploadImageAsync(
                    request.Dto.Image,
                    "Classrooms/Images"
               );
            }


            await _unitOfWork.Repository<Classroom>().UpdateAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            var dto = await _mediator.Send(new GetClassroomByIdQuery { Id = entity.Id });

            return ResponseResult<ClassroomDto>.Success(dto.Data, _localizer["UPDATED_SUCCESSFULLY"]);

        }
    }
}