using GradeX.Application.Features.Materials.Queries.GetById;

namespace GradeX.Application.Features.Materials.Commands.Update
{
    public class UpdateMaterialHandler(IUnitOfWork _unitOfWork, IMapper _mapper, IMediator _mediator, IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<UpdateMaterialCommand, ResponseResult<MaterialDto>>
    {
        public async Task<ResponseResult<MaterialDto>> Handle(UpdateMaterialCommand request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.Repository<Material>().GetByIdAsync(request.Id);

            if (entity == null)
                return ResponseResult<MaterialDto>.Error(_localizer["NOT_FOUND"]);

            _mapper.Map(request.Dto, entity);

            if (request.Dto.GradeIds != null)
            {
                var oldGrades = await _unitOfWork.Repository<MaterialGrade>()
                    .GetAllAsTracking(x => x.materialId == entity.Id)
                    .ToListAsync(cancellationToken);

                if (oldGrades.Any())
                    await _unitOfWork.Repository<MaterialGrade>().DeleteRangeAsync(oldGrades);

                foreach (var gradeId in request.Dto.GradeIds)
                {
                    entity.MaterialGrades.Add(new MaterialGrade
                    {
                        materialId = entity.Id,
                        GradeId = gradeId
                    });
                }
            }

            await _unitOfWork.Repository<Material>().UpdateAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            var dto = await _mediator.Send(new GetMaterialByIdQuery { Id = entity.Id });

            return ResponseResult<MaterialDto>.Success(dto.Data, _localizer["UPDATED_SUCCESSFULLY"]);
        }
    }

}