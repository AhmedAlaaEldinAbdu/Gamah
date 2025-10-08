using GradeX.Infrastructure.UnitOfWorks;
using MediatR;

namespace GradeX.Application.Features.Education.Grade.Command.DeleteGrade
{
    public class DeleteGradeCommand : IRequest<bool>
    {
        public Guid Id { get; set; }
    }

    public class DeleteGradeCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<DeleteGradeCommand, bool>
    {
      

        public async Task<bool> Handle(DeleteGradeCommand request, CancellationToken cancellationToken)
        {
            var gradeRepo = unitOfWork.Repository<Domain.Entities.Education.Grade>();
            var grade = await gradeRepo.GetByIdAsync(request.Id);

            if (grade == null)
                throw new KeyNotFoundException("Grade not found");

            await gradeRepo.DeleteAsync(grade);
            await unitOfWork.SaveChangesAsync();

            return true;
        }
    }
}
