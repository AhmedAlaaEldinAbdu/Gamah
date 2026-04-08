namespace GradeX.Application.Features.Education.Grade.Command.DeleteGrade
{
    public class DeleteGradeCommand : IRequest<Ardalis.Result.Result<Guid>>
    {
        public Guid Id { get; set; }
    }

    public class DeleteGradeCommandHandler(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> _localizer) 
        : IRequestHandler<DeleteGradeCommand, Ardalis.Result.Result<Guid>>
    {
        public async Task<Ardalis.Result.Result<Guid>> Handle(DeleteGradeCommand request, CancellationToken cancellationToken)
        {
            var gradeRepo = unitOfWork.Repository<Domain.Entities.Education.Grade>();
            var grade = await gradeRepo.GetByIdAsync(request.Id);

            if (grade == null)
                return Ardalis.Result.Result.Error("NOT_FOUND");

            await gradeRepo.DeleteAsync(grade);
            await unitOfWork.SaveChangesAsync();
            await unitOfWork.CommitAsync();

            return Ardalis.Result.Result.Success(request.Id, _localizer["DELETED_SUCCESSFULY"]);
        }
    }
}
