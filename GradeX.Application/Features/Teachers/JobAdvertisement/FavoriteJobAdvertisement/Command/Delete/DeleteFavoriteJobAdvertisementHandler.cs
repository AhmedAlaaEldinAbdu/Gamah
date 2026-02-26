using GradeX.Application.Common.Response.Exceptions;

namespace GradeX.Application.Features.Teachers.JobAdvertisement.FavoriteJobAdvertisement.Command.Delete
{
    public class DeleteFavoriteJobAdvertisementHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer) :
        IRequestHandler<DeleteFavoriteJobAdvertisementCommand, TeacherResponseResult<bool>>
    {
        public async Task<TeacherResponseResult<bool>> Handle(DeleteFavoriteJobAdvertisementCommand request, CancellationToken cancellationToken)
        {
            var favoriteJobAds = await _unitOfWork.Repository<TeacherFavoriteJobAdvertisement>()
                .GetAllAsTracking(x => x.Id == request.Id)
                .FirstOrDefaultAsync();

            if (favoriteJobAds == null)
            {
                throw new NotFoundException(_localizer["NOT_FOUND"]);
            }

            await _unitOfWork.Repository<TeacherFavoriteJobAdvertisement>().DeleteAsync(favoriteJobAds);

            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            return TeacherResponseResult<bool>.Success(true, _localizer["DELETED_SUCCESSFULY"]);
        }
    }
}