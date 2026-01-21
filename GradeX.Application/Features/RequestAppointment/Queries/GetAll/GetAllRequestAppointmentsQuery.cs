
namespace GradeX.Application.Features.RequestAppointments.Queries.GetAll
{
    public class GetAllRequestAppointmentsQuery : IRequest<ResponseResult<GetAllRequestAppointmentDto>>
    {
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 10;


    }
}