using GradeX.Application.Features.Teachers.JobAdvertisement.FavoriteJobAdvertisement.Dto;

namespace GradeX.Application.Features.Teachers.JobAdvertisement.FavoriteJobAdvertisement.Command.Post
{
    public class PostFavoriteJobAdvertisementCommand : IRequest<TeacherResponseResult<bool>>
    {
        public CreateFavoriteJobAdvertisementDto request { get; set; }
    }
}
