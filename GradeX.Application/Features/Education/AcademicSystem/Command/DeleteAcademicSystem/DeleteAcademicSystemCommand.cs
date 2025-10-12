using GradeX.Domain.Entities.Education;

namespace GradeX.Application.Features.Education.AcademicSystem.Command.DeleteAcademicSystem
{
    public class DeleteAcademicSystemCommand : IRequest<Ardalis.Result.Result<Guid>>
    {
        public Guid Id { get; set; }
    }

    public class DeleteAcademicSystemCommandHandler : IRequestHandler<DeleteAcademicSystemCommand, Ardalis.Result.Result<Guid>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public DeleteAcademicSystemCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Ardalis.Result.Result<Guid>> Handle(DeleteAcademicSystemCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var academicSystem = await _unitOfWork.Repository<Domain.Entities.Education.AcademicSystem>()
                    .GetByIdAsync(request.Id);

                if (academicSystem == null)
                    return Ardalis.Result.Result.Error("Academic system not found");

                var subRelations = await _unitOfWork.Repository<AcademicsystemSubSystem>()
                    .GetAllAsTracking(x => x.AcademicSystemId == request.Id)
                    .ToListAsync(cancellationToken);

                if (subRelations.Any())
                    await _unitOfWork.Repository<AcademicsystemSubSystem>().DeleteRangeAsync(subRelations);

                var countryRelations = await _unitOfWork.Repository<AcademicSystemCountry>()
                    .GetAllAsTracking(x => x.AcademicSystemId == request.Id)
                    .ToListAsync(cancellationToken);

                if (countryRelations.Any())
                    await _unitOfWork.Repository<AcademicSystemCountry>().DeleteRangeAsync(countryRelations);

                await _unitOfWork.Repository<Domain.Entities.Education.AcademicSystem>().DeleteAsync(academicSystem);
                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitAsync();    

                return Ardalis.Result.Result.Success(request.Id, "DELETEDSUCCESSFULY");
            }
            catch (Exception ex)
            {
                return Ardalis.Result.Result.Error($"Error deleting Academic system: {ex.Message}");
            }
        }
    }
}
