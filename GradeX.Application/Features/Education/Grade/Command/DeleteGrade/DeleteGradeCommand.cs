using Ardalis.Result;
using GradeX.Infrastructure.UnitOfWorks;
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;

namespace GradeX.Application.Features.Education.Grade.Command.DeleteGrade
{
    public class DeleteGradeCommand : IRequest<Result<Guid>>
    {
        public Guid Id { get; set; }
    }

    public class DeleteGradeCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<DeleteGradeCommand, Result<Guid>>
    {
      

        public async Task<Result<Guid>> Handle(DeleteGradeCommand request, CancellationToken cancellationToken)
        {
            var gradeRepo = unitOfWork.Repository<Domain.Entities.Education.Grade>();
            var grade = await gradeRepo.GetByIdAsync(request.Id);

            if (grade == null)
                return Result.Error("NOT_FOUND");

            await gradeRepo.DeleteAsync(grade);
            await unitOfWork.SaveChangesAsync();

            return Result.Success(request.Id, "DELETED_SUCCESSFULY");
        }
    }
}
