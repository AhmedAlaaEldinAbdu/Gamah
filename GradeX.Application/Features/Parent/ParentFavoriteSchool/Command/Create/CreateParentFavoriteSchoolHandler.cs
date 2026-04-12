namespace GradeX.Application.Features.Parent.ParentFavoriteSchool.Command.Create
{
    public class CreateParentFavoriteSchoolHandler(
        IUnitOfWork _unitOfWork, ICurrentUser _currentUser, IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<CreateParentFavoriteSchoolCommand, ResponseResult<bool>>
    {
        public async Task<ResponseResult<bool>> Handle(CreateParentFavoriteSchoolCommand request, CancellationToken cancellationToken)
        {
            var parent = await _unitOfWork
            .Repository<Domain.Entities.Parents.Parent>()
            .GetAllAsNoTracking(t => t.UserId == _currentUser.Id.ToString())
            .FirstOrDefaultAsync(cancellationToken);

            if (parent == null)
                return ResponseResult<bool>.Error(_localizer["NOT_FOUND"]);

            var favoriteSchoolBranch = new Domain.Entities.Parents.ParentFavoriteSchool
            {
                SchoolBranchId = request.SchoolBranchId,
                ParentId = parent.Id
            };

            await _unitOfWork.Repository<Domain.Entities.Parents.ParentFavoriteSchool>().AddAsync(favoriteSchoolBranch);

            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            return ResponseResult<bool>.Success(true, _localizer["ADDED_SUCCESSFULY"]);
        }
    }
}
