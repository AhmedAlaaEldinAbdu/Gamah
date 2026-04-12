namespace GradeX.Application.Features.Parent.ParentFavoriteSchool.Command.Delete
{
    public class DeleteParentFavoriteSchoolCommand : IRequest<ResponseResult<bool>>
    {
        public Guid Id { get; set; }
    }
}
