
namespace GradeX.Application.Features.RequestAppointments.Commands.Create
{
    public class CreateRequestAppointmentCommand : IRequest<ResponseResult<RequestAppointmentDto>>
    {

        public CreateRequestAppointmentDto Dto { get; set; }


    }
}


