namespace GradeX.Application.Features.Teachers.JobAdvertisement.FavoriteJobAdvertisement.Command.Delete
{
    public class DeleteFavoriteJobAdvertisementCommand : IRequest<TeacherResponseResult<bool>>
    {
        public Guid Id { get; set; }
    }
}
