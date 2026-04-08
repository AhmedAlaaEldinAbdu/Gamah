using GradeX.Application.Features.RequestAppointments.Queries.GetById;

namespace GradeX.Application.Features.RequestAppointments.Commands.Update
{
    public class UpdateRequestAppointmentHandler(
        IUnitOfWork _unitOfWork, IMapper _mapper, IMediator _mediator, IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<UpdateRequestAppointmentCommand, ResponseResult<RequestAppointmentDto>>
    {


        public async Task<ResponseResult<RequestAppointmentDto>> Handle(UpdateRequestAppointmentCommand request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.Repository<RequestAppointment>().GetByIdAsync(request.Id);

            if (entity == null)
                return ResponseResult<RequestAppointmentDto>.Error(_localizer["NOT_FOUND"]);

            _mapper.Map(request.Dto, entity);


            await _unitOfWork.Repository<RequestAppointment>().UpdateAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            var dto = await _mediator.Send(new GetRequestAppointmentByIdQuery { Id = entity.Id });

            return ResponseResult<RequestAppointmentDto>.Success(dto.Data, _localizer["UPDATED_SUCCESSFULLY"]);

        }
    }

}