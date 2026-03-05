using GradeX.Application.Features.LKAdministrativePositions.Queries.GetById;

namespace GradeX.Application.Features.LKAdministrativePositions.Commands.Update
{
    public class UpdateLKAdministrativePositionHandler(IUnitOfWork _unitOfWork, IMapper _mapper, IMediator _mediator
        , IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<UpdateLKAdministrativePositionCommand, ResponseResult<LKAdministrativePositionDto>>
    {


        public async Task<ResponseResult<LKAdministrativePositionDto>> Handle(UpdateLKAdministrativePositionCommand request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.LKRepository<LKAdministrativePosition>().GetByIdAsync(request.Id);

            if (entity == null)
                return ResponseResult<LKAdministrativePositionDto>.Error(_localizer["NOT_FOUND"]);

            _mapper.Map(request.Dto, entity);


            await _unitOfWork.LKRepository<LKAdministrativePosition>().UpdateAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            var dto = await _mediator.Send(new GetLKAdministrativePositionByIdQuery { Id = entity.Id });

            return ResponseResult<LKAdministrativePositionDto>.Success(dto.Data, _localizer["UPDATED_SUCCESSFULLY"]);

        }
    }

}