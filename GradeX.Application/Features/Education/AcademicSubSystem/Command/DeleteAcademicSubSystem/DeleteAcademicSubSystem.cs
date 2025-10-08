using Ardalis.Result;
using GradeX.Infrastructure.UnitOfWorks;
using MediatR;

namespace GradeX.Application.Features.Education.AcademicSubSystem.Commands.DeleteAcademicSubSystem
{
    public class DeleteAcademicSubSystemCommand : IRequest<Result<Guid>>
    {
        public Guid Id { get; set; }
    }

    public class DeleteAcademicSubSystemCommandHandler : IRequestHandler<DeleteAcademicSubSystemCommand, Result<Guid>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public DeleteAcademicSubSystemCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<Guid>> Handle(DeleteAcademicSubSystemCommand request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.Repository<Domain.Entities.Education.AcademicSubSystem>().GetByIdAsync(request.Id);

            if (entity == null)
                return Result.Error("NOT_FOUND");

         await   _unitOfWork.Repository<Domain.Entities.Education.AcademicSubSystem>().DeleteAsync(entity);
            await _unitOfWork.SaveChangesAsync();

            return Result.Success(request.Id,"DELETED_SUCCESSFULLY");
        }
    }
}
