using GradeX.Application.Features.LKLevels.Queries.GetById;

namespace GradeX.Application.Features.LKLevels.Commands.Create

{
    public class CreateLKLevelsHandler(IUnitOfWork _unitOfWork, IMapper _mapper, IMediator _mediator)
        : IRequestHandler<CreateLKLevelsCommand, ResponseResult<LKLevelsDto>>
    {
        public async Task<ResponseResult<LKLevelsDto>> Handle(CreateLKLevelsCommand request, CancellationToken cancellationToken)
        {
            var entity = _mapper.Map<Domain.Entities.LookUps.LKLevel>(request.Dto);

            entity.IsSeed = false;

            await _unitOfWork.LKRepository<LKLevel>().AddAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            var dto = await _mediator.Send(new GetLKLevelByIdQuery { Id = entity.Id });

            return ResponseResult<LKLevelsDto>.Success(dto.Data, "ADDED_SUCCESSFULY");
        }
    }

}
