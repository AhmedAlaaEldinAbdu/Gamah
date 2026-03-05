
namespace GradeX.Application.Features.LKTeacherLevels.Commands.Delete
{
    public class DeleteLKTeacherLevelHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer) : IRequestHandler<DeleteLKTeacherLevelCommand, ResponseResult<Guid>>
    {


        public async Task<ResponseResult<Guid>> Handle(DeleteLKTeacherLevelCommand request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.LKRepository<LKTeacherLevel>().GetByIdAsync(request.Id);

            if (entity == null)
                return ResponseResult<Guid>.Error(_localizer["NOT_FOUND"]);

            await _unitOfWork.LKRepository<LKTeacherLevel>().DeleteAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            return ResponseResult<Guid>.Success(request.Id, _localizer["DELETED_SUCCESSFULLY"]);
        }
    }

}
