namespace GradeX.Application.Features.Education.AcademicSubSystem.Commands.DeleteAcademicSubSystem
{
    public class DeleteAcademicSubSystemCommand : IRequest<Ardalis.Result.Result<Guid>>
    {
        public Guid Id { get; set; }
    }

    public class DeleteAcademicSubSystemCommandHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<DeleteAcademicSubSystemCommand, Ardalis.Result.Result<Guid>>
    {

        public async Task<Ardalis.Result.Result<Guid>> Handle(DeleteAcademicSubSystemCommand request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.Repository<Domain.Entities.Education.AcademicSubSystem>().GetByIdAsync(request.Id);

            if (entity == null)
                return Ardalis.Result.Result.Error(_localizer["NOT_FOUND"]);

            await _unitOfWork.Repository<Domain.Entities.Education.AcademicSubSystem>().DeleteAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            return Ardalis.Result.Result.Success(request.Id, _localizer["DELETED_SUCCESSFULLY"]);
        }
    }
}
