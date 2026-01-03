
namespace GradeX.Application.Features.RequestAppointments.Commands.Delete
{
    public class DeleteRequestAppointmentValidator : AbstractValidator<DeleteRequestAppointmentCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public DeleteRequestAppointmentValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
            RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("RequestAppointment.IdRequired");
        }
    }
}
