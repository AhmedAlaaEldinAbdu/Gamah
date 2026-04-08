namespace GradeX.Application.Helpers.Interface
{
    public interface IHangfireJobService
    {
        Task DeleteExpiredOtpsAsync();
        Task UpdateExpiredAnnouncementsAsync();
    }
}
