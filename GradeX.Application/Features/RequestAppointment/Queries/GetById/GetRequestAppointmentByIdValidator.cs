

namespace GradeX.Application.Features.RequestAppointments.Queries.GetById
{
    public class GetRequestAppointmentByIdValidator : AbstractValidator<GetRequestAppointmentByIdQuery>
    {
        public GetRequestAppointmentByIdValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty()
                .WithMessage("RequestAppointment.IdRequired");
        }
    }
}
