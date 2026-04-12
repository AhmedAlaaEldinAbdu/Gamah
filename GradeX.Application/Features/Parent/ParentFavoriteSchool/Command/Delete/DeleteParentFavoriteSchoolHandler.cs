namespace GradeX.Application.Features.Parent.ParentFavoriteSchool.Command.Delete
{
    public class DeleteParentFavoriteSchoolHandler(
        IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<DeleteParentFavoriteSchoolCommand, ResponseResult<bool>>
    {
        public async Task<ResponseResult<bool>> Handle(DeleteParentFavoriteSchoolCommand request, CancellationToken cancellationToken)
        {
            var favoriteJobAds = await _unitOfWork.Repository<Domain.Entities.Parents.ParentFavoriteSchool>()
                .GetAllAsTracking(x => x.Id == request.Id)
                .FirstOrDefaultAsync();

            if (favoriteJobAds == null)
                return ResponseResult<bool>.Error(_localizer["NOT_FOUND"]);

            await _unitOfWork.Repository<Domain.Entities.Parents.ParentFavoriteSchool>().DeleteAsync(favoriteJobAds);

            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            return ResponseResult<bool>.Success(true, _localizer["DELETED_SUCCESSFULY"]);
        }
    }
}
