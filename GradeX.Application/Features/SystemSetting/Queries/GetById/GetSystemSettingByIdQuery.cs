
namespace GradeX.Application.Features.SystemSettings.Queries.GetById
{
    public class GetSystemSettingByIdQuery : IRequest<Ardalis.Result.Result<SystemSettingDto>>
    {
        public Guid Id { get; set; }
    }
}