using GradeX.Application.Features.LKAdministrativePositions.Queries.GetById;

namespace GradeX.Application.Features.LKAdministrativePositions.Commands.Create

{
    public class CreateLKAdministrativePositionHandler(IUnitOfWork _unitOfWork, IMapper _mapper, IMediator _mediator) : IRequestHandler<CreateLKAdministrativePositionCommand, ResponseResult<LKAdministrativePositionDto>>
    {


        public async Task<ResponseResult<LKAdministrativePositionDto>> Handle(CreateLKAdministrativePositionCommand request, CancellationToken cancellationToken)
        {


            var entity = _mapper.Map<LKAdministrativePosition>(request.Dto);


            await _unitOfWork.LKRepository<LKAdministrativePosition>().AddAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            var dto = await _mediator.Send(new GetLKAdministrativePositionByIdQuery { Id = entity.Id });

            return ResponseResult<LKAdministrativePositionDto>.Success(dto.Data, "ADDED_SUCCESSFULY");
        }
    }

}
