using GradeX.Application.Helpers.Interface;

public static class HangfireJobsExtensions
{
    public static void AddRecurringJobs(this IApplicationBuilder app)
    {
        RecurringJob.AddOrUpdate<IHangfireJobService>("Delete-Expired-Otps",
            x => x.DeleteExpiredOtpsAsync(),
            "* * * * *", // كل دقيقة
    new RecurringJobOptions
    {
        TimeZone = TimeZoneInfo.FindSystemTimeZoneById("Egypt Standard Time")
    });
    }
}