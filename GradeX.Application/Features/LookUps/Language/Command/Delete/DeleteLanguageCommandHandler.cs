
namespace GradeX.Application.Features.LookUps.Language.Command.Delete
{
    public class DeleteLanguageCommandHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<DeleteLanguageCommand, ResponseResult<Guid>>
    {
        public async Task<ResponseResult<Guid>> Handle(DeleteLanguageCommand request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.LKRepository<Domain.Entities.LookUps.LKLanguage>().GetByIdAsync(request.Id);

            if (entity == null)
                return ResponseResult<Guid>.Error("NOT_FOUND");

            await _unitOfWork.LKRepository<Domain.Entities.LookUps.LKLanguage>().DeleteAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            return ResponseResult<Guid>.Success(request.Id, _localizer["DELETED_SUCCESSFULLY"]);
        }
    }
}
