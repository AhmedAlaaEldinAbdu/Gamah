using GradeX.Application.Features.Materials.Queries.GetById;

namespace GradeX.Application.Features.Materials.Commands.Create
{
    public class CreateMaterialHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer, IMediator _mediator)
        : IRequestHandler<CreateMaterialCommand, ResponseResult<MaterialDto>>
    {
        public async Task<ResponseResult<MaterialDto>> Handle(CreateMaterialCommand request, CancellationToken cancellationToken)
        {
            var entity = new Material
            {
                Name = request.Dto.Name,
                NameEn = request.Dto.NameEn,
                SchoolBranchesId=request.Dto.SchoolBranchesId,
                MaterialLevel = request.Dto.MaterialLevel,
            };

           
            if (request.Dto.GradeIds != null && request.Dto.GradeIds.Any())
            {
                entity.MaterialGrades = request.Dto.GradeIds
                    .Select(gradeId => new MaterialGrade
                    {
                        GradeId = gradeId
                    })
                    .ToList();
            }

            await _unitOfWork.Repository<Material>().AddAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            var dto = await _mediator.Send(new GetMaterialByIdQuery { Id = entity.Id });

            return ResponseResult<MaterialDto>.Success(dto.Data, _localizer["ADDED_SUCCESSFULY"]);
        }
    }

}
