namespace GradeX.Application.Features.School.RegistrationAnouncement.Query.GetById
{
    public class GetRegistrationAnouncementByIdQuery : IRequest<ResponseResult<RegistrationAnouncementDto>>
    {
        public Guid Id { get; set; }
    }
}
