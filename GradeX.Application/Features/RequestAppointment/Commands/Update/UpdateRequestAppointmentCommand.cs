
namespace GradeX.Application.Features.RequestAppointments.Commands.Update
{
    public class UpdateRequestAppointmentCommand : IRequest<ResponseResult<RequestAppointmentDto>>
    {
        public Guid Id { get; set; }

        public CreateRequestAppointmentDto Dto { get; set; }

    }
}