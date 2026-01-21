
namespace GradeX.Application.Features.RequestAppointments.Queries.GetById
{
    public class GetRequestAppointmentByIdQuery : IRequest<ResponseResult<RequestAppointmentDto>>
    {
        public Guid Id { get; set; }
    }
}