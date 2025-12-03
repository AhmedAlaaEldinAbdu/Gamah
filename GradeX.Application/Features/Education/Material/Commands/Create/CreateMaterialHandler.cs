using GradeX.Application.Features.Materials.Queries.GetById;

namespace GradeX.Application.Features.Materials.Commands.Create
{
    public class CreateMaterialHandler(IUnitOfWork _unitOfWork, IMapper _mapper, IMediator _mediator) : IRequestHandler<CreateMaterialCommand, ResponseResult<MaterialDto>>
    {
        public async Task<ResponseResult<MaterialDto>> Handle(CreateMaterialCommand request, CancellationToken cancellationToken)
        {
            var entity = new Material
            {
                Name = request.Dto.Name,
                NameEn = request.Dto.NameEn,
                MaterialLevel = request.Dto.MaterialLevel,
            };

           
            if (request.Dto.lKSchoolStageIds != null && request.Dto.lKSchoolStageIds.Any())
            {
                entity.MaterialStages = request.Dto.lKSchoolStageIds
                    .Select(stageId => new MaterialStage
                    {
                        lKSchoolStageId = stageId
                    })
                    .ToList();
            }

            await _unitOfWork.Repository<Material>().AddAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            var dto = await _mediator.Send(new GetMaterialByIdQuery { Id = entity.Id });

            return ResponseResult<MaterialDto>.Success(dto.Data, "ADDED_SUCCESSFULY");
        }
    }

}
