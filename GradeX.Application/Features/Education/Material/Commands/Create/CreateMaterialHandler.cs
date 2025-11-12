using GradeX.Application.Features.Materials.Queries.GetById;

namespace GradeX.Application.Features.Materials.Commands.Create

{
    public class CreateMaterialHandler(IUnitOfWork _unitOfWork, IMapper _mapper, IMediator _mediator) : IRequestHandler<CreateMaterialCommand, ResponseResult<MaterialDto>>
    {


        public async Task<ResponseResult<MaterialDto>> Handle(CreateMaterialCommand request, CancellationToken cancellationToken)
        {


            var entity = _mapper.Map<Material>(request.Dto);


            await _unitOfWork.Repository<Material>().AddAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            var dto = await _mediator.Send(new GetMaterialByIdQuery { Id = entity.Id });

            return ResponseResult<MaterialDto>.Success(dto.Data, "ADDED_SUCCESSFULY");
        }
    }

}
