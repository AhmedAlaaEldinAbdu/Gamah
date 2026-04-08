using GradeX.Application.Helpers.Interface;

public static class HangfireJobsExtensions
{
    public static void AddRecurringJobs(this IApplicationBuilder app)
    {
        //حذف ال OTP 
        RecurringJob.AddOrUpdate<IHangfireJobService>("Delete-Expired-Otps",
            x => x.DeleteExpiredOtpsAsync(),
            "* * * * *", // كل دقيقة
            new RecurringJobOptions
            {
                TimeZone = TimeZoneInfo.FindSystemTimeZoneById("Egypt Standard Time")
            });

        //تحديث حالة اعلان التسجيل
        RecurringJob.AddOrUpdate<IHangfireJobService>(
            "Update-Registration-Status",
            x => x.UpdateExpiredAnnouncementsAsync(),
            "*/5 * * * *", // كل 5 دقايق
            new RecurringJobOptions
            {
                TimeZone = TimeZoneInfo.FindSystemTimeZoneById("Egypt Standard Time")
            });
    }

}