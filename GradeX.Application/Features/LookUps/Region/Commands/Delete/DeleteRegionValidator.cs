
namespace GradeX.Application.Features.Regions.Commands.Delete
{
    public class DeleteRegionValidator : AbstractValidator<DeleteRegionCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public DeleteRegionValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
            RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("Region.IdRequired");
        }
    }
}
