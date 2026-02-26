using GradeX.Application.Common.Response.Exceptions;

namespace GradeX.Application.Features.Teachers.JobAdvertisement.FavoriteJobAdvertisement.Command.Post
{
    public class PostFavoriteJobAdvertisementHandler(
        IUnitOfWork _unitOfWork, ICurrentUser _currentUser, IStringLocalizer<SharedResource> _localizer) :
        IRequestHandler<PostFavoriteJobAdvertisementCommand, TeacherResponseResult<bool>>
    {
        public async Task<TeacherResponseResult<bool>> Handle(PostFavoriteJobAdvertisementCommand request, CancellationToken cancellationToken)
        {
            var teacher = await _unitOfWork
            .Repository<Teacher>()
            .GetAllAsNoTracking(t => t.UserId == _currentUser.Id.ToString())
            .FirstOrDefaultAsync(cancellationToken);

            if (teacher == null)
                throw new NotFoundException(_localizer["TEACHER_NOT_FOUND"]);

            var favoriteJobAdvertisement = new TeacherFavoriteJobAdvertisement
            {
                JobAdvertisementId = request.request.JobAdvertisementId,
                TeacherId = teacher.Id
            };

            await _unitOfWork.Repository<TeacherFavoriteJobAdvertisement>().AddAsync(favoriteJobAdvertisement);

            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            return TeacherResponseResult<bool>.Success(true, _localizer["ADDED_SUCCESSFULY"]);
        }
    }
}
