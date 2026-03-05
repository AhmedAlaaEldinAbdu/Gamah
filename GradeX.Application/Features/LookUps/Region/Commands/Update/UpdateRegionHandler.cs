using GradeX.Application.Features.Regions.Queries.GetById;

namespace GradeX.Application.Features.Regions.Commands.Update
{
    public class UpdateRegionHandler(IUnitOfWork _unitOfWork, IMapper _mapper, IMediator _mediator,
        IStringLocalizer<SharedResource> _localizer) : IRequestHandler<UpdateRegionCommand, Ardalis.Result.Result<RegionDto>>
    {


        public async Task<Ardalis.Result.Result<RegionDto>> Handle(UpdateRegionCommand request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.LKRepository<Region>().GetByIdAsync(request.Id);

            if (entity == null)
                return Ardalis.Result.Result.Error(_localizer["NOT_FOUND"]);

            _mapper.Map(request.Dto, entity);


            await _unitOfWork.LKRepository<Region>().UpdateAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            var dto = _mediator.Send(new GetRegionByIdQuery { Id = entity.Id });

            return Ardalis.Result.Result.Success(dto.Result, _localizer["UPDATED_SUCCESSFULLY"]);

        }
    }

}