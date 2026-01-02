

namespace GradeX.Application.Features.RequestAppointments.Commands.Delete
{
    public class DeleteRequestAppointmentCommand : IRequest<ResponseResult<Guid>>
    {
        public Guid Id { get; set; }
    }
}