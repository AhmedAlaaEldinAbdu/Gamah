using GradeX.Application.Features.Citys.Queries.GetById;

namespace GradeX.Application.Features.Citys.Commands.Update
{
    public class UpdateCityHandler(IUnitOfWork _unitOfWork, IMapper _mapper, IMediator _mediator) : IRequestHandler<UpdateCityCommand, Ardalis.Result.Result<CityDto>>
    {


        public async Task<Ardalis.Result.Result<CityDto>> Handle(UpdateCityCommand request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.LKRepository<City>().GetByIdAsync(request.Id);

            if (entity == null)
                return Ardalis.Result.Result.Error("NOT_FOUND");

            _mapper.Map(request.Dto, entity);


            await _unitOfWork.LKRepository<City>().UpdateAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            var dto = _mediator.Send(new GetCityByIdQuery { Id = entity.Id });

            return Ardalis.Result.Result.Success(dto.Result, "UPDATED_SUCCESSFULLY");

        }
    }

}