using GradeX.Application.Features.LKLevels.Queries.GetById;

namespace GradeX.Application.Features.LKLevels.Commands.Update
{
    public class UpdateLKLevelsHandler(IUnitOfWork _unitOfWork, IMapper _mapper, IMediator _mediator
        , IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<UpdateLKLevelsCommand, ResponseResult<LKLevelsDto>>
    {
        public async Task<ResponseResult<LKLevelsDto>> Handle(UpdateLKLevelsCommand request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.LKRepository<LKLevel>().GetByIdAsync(request.Id);

            if (entity == null)
                return ResponseResult<LKLevelsDto>.Error(_localizer["NOT_FOUND"]);

            _mapper.Map(request.Dto, entity);


            await _unitOfWork.LKRepository<LKLevel>().UpdateAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            var dto = await _mediator.Send(new GetLKLevelByIdQuery { Id = entity.Id });

            return ResponseResult<LKLevelsDto>.Success(dto.Data, _localizer["UPDATED_SUCCESSFULLY"]);

        }
    }

}