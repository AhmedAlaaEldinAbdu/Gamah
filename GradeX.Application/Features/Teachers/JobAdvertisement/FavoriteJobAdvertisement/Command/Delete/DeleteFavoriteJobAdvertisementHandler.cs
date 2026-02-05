using GradeX.Application.Common.Response.Exceptions;

namespace GradeX.Application.Features.Teachers.JobAdvertisement.FavoriteJobAdvertisement.Command.Delete
{
    public class DeleteFavoriteJobAdvertisementHandler(IUnitOfWork _unitOfWork) :
        IRequestHandler<DeleteFavoriteJobAdvertisementCommand, TeacherResponseResult<bool>>
    {
        public async Task<TeacherResponseResult<bool>> Handle(DeleteFavoriteJobAdvertisementCommand request, CancellationToken cancellationToken)
        {
            var favoriteJobAds = await _unitOfWork.Repository<TeacherFavoriteJobAdvertisement>()
                .GetAllAsTracking(x => x.Id == request.Id)
                .FirstOrDefaultAsync();

            if (favoriteJobAds == null)
            {
                throw new NotFoundException("NotFound");
            }

            await _unitOfWork.Repository<TeacherFavoriteJobAdvertisement>().DeleteAsync(favoriteJobAds);

            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            return TeacherResponseResult<bool>.Success(true, "DELETED_SUCCESSFULY");
        }
    }
}