namespace GradeX.Application.Features.Parent.ParentFavoriteSchool.Command.Create
{
    public class CreateParentFavoriteSchoolCommand : IRequest<ResponseResult<bool>>
    {
        public Guid SchoolBranchId { get; set; }
    }
}
