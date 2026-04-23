using GradeX.Application.Features.Classrooms.Queries.GetById;

namespace GradeX.Application.Features.Classrooms.Commands.Create
{
    public class CreateClassroomHandler(
        IUnitOfWork _unitOfWork,
        IMapper _mapper,
        IMediator _mediator,
        IStringLocalizer<SharedResource> _localizer,
        IUploadService _uploadService
    ) : IRequestHandler<CreateClassroomCommand, ResponseResult<List<ClassroomDto>>>
    {
        public async Task<ResponseResult<List<ClassroomDto>>> Handle(CreateClassroomCommand request, CancellationToken cancellationToken)
        {
            var resultList = new List<ClassroomDto>();

            foreach (var dto in request.Dtos)
            {
                var entity = _mapper.Map<Classroom>(dto);
                entity.SchoolBrancheId=dto.schoolBranchId;

                if (dto.Image != null)
                {
                    entity.ImagePath = await _uploadService.UploadImageAsync(dto.Image, "Classrooms/Images");
                }

                await _unitOfWork.Repository<Classroom>().AddAsync(entity);
                await _unitOfWork.SaveChangesAsync();

                var result = await _mediator.Send(new GetClassroomByIdQuery { Id = entity.Id });
                if (result.Data != null)
                    resultList.Add(result.Data);
            }

            await _unitOfWork.CommitAsync();

            return ResponseResult<List<ClassroomDto>>.Success(resultList, _localizer["ADDED_SUCCESSFULLY"]);
        }
    }
}
