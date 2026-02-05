using GradeX.Application.Features.RegistrationAdvertisements.Queries.GetById;

namespace GradeX.Application.Features.RegistrationAdvertisements.Commands.Create

{
    public class CreateRegistrationAdvertisementHandler(IUnitOfWork _unitOfWork, IMapper _mapper, IMediator _mediator) : IRequestHandler<CreateRegistrationAdvertisementCommand, ResponseResult<RegistrationAdvertisementDto>>
    {


        public async Task<ResponseResult<RegistrationAdvertisementDto>> Handle(CreateRegistrationAdvertisementCommand request, CancellationToken cancellationToken)
        {


            var entity = new RegistrationAdvertisement
            {
                LKSchoolStageId = request.Dto.LKSchoolStageId,
                StartDate = request.Dto.StartDate,
                EndDate = request.Dto.EndDate,
            };


            await _unitOfWork.Repository<RegistrationAdvertisement>().AddAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            var dto = await _mediator.Send(new GetRegistrationAdvertisementByIdQuery { Id = entity.Id });

            return ResponseResult<RegistrationAdvertisementDto>.Success(dto.Data, "ADDED_SUCCESSFULY");
        }
    }

}
