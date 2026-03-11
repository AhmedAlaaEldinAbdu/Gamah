using GradeX.Application.Features.RequestAppointments.Queries.GetById;

namespace GradeX.Application.Features.RequestAppointments.Commands.Create

{
    public class CreateRequestAppointmentHandler(
        IUnitOfWork _unitOfWork, IMapper _mapper, IMediator _mediator, IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<CreateRequestAppointmentCommand, ResponseResult<RequestAppointmentDto>>
    {
        public async Task<ResponseResult<RequestAppointmentDto>> Handle(CreateRequestAppointmentCommand request, CancellationToken cancellationToken)
        {


            var entity = _mapper.Map<RequestAppointment>(request.Dto);


            await _unitOfWork.Repository<RequestAppointment>().AddAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            var dto = await _mediator.Send(new GetRequestAppointmentByIdQuery { Id = entity.Id });

            return ResponseResult<RequestAppointmentDto>.Success(dto.Data, _localizer["ADDED_SUCCESSFULY"]);
        }
    }

}
