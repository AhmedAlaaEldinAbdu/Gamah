using GradeX.Application.Features.Regions.Queries.GetById;

namespace GradeX.Application.Features.Regions.Commands.Create

{
    public class CreateRegionHandler(IUnitOfWork _unitOfWork, IMapper _mapper, IMediator _mediator, IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<CreateRegionCommand, Ardalis.Result.Result<RegionDto>>
    {


        public async Task<Ardalis.Result.Result<RegionDto>> Handle(CreateRegionCommand request, CancellationToken cancellationToken)
        {


            var entity = _mapper.Map<Region>(request.Dto);


            await _unitOfWork.LKRepository<Region>().AddAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            var dto = _mediator.Send(new GetRegionByIdQuery { Id = entity.Id });

            return Ardalis.Result.Result.Success(dto.Result, _localizer["ADDED_SUCCESSFULY"]);
        }
    }

}
