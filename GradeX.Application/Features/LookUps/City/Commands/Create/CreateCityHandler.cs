
using GradeX.Application.Features.Citys.Queries.GetById;

namespace GradeX.Application.Features.Citys.Commands.Create

{   
    public class CreateCityHandler(IUnitOfWork _unitOfWork, IMapper _mapper, IMediator _mediator) : IRequestHandler<CreateCityCommand, Ardalis.Result.Result<CityDto>>
    {


        public async Task<Ardalis.Result.Result<CityDto>> Handle(CreateCityCommand request, CancellationToken cancellationToken)
        {


            var entity = _mapper.Map<City>(request.Dto);


            await _unitOfWork.LKRepository<City>().AddAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            var dto = _mediator.Send(new GetCityByIdQuery { Id = entity.Id });

            return Ardalis.Result.Result.Success(dto.Result, "ADDED_SUCCESSFULY");
        }
    }

}
