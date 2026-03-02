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


            await _unitOfWork.Repository<Material>().UpdateAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            var dto = await _mediator.Send(new GetMaterialByIdQuery { Id = entity.Id });

            return ResponseResult<MaterialDto>.Success(dto.Data, _localizer["UPDATED_SUCCESSFULLY"]);

        }
    }

}