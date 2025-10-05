using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;


namespace GradeX.Infrastructure.Data;

public class GradeXDbContextSeeding
{
    public static async Task SeedData(GradeXDbContext GradeXDbContext, string contentRootPath, IConfiguration configuration,
                                        ILogger<GradeXDbContextSeeding> logger, int? retry = 0)
    {
        int retryForAvaiability = retry.Value;
        try
        {


        }
        catch (Exception ex)
        {
            if (retryForAvaiability < 10)
            {
                retryForAvaiability++;

                logger.LogError(ex, "EXCEPTION ERROR while migrating {DbContextName}", nameof(GradeXDbContext));

                await SeedData(GradeXDbContext, contentRootPath, configuration, logger, retryForAvaiability);
            }
        }
    }

    //private static async Task AddAttachmentTypesAsync(GradeXDbContext dbContext, ILogger<GradeXDbContextSeeding> logger)
    //{
    //    if (!dbContext.AttachmentTypes.Any())
    //    {
    //        await dbContext.AttachmentTypes.AddAsync(new AttachmentType
    //        {
    //            Id = 1,
    //            Name = "LicenseCerificates",
    //            AllowExtensions = ".pdf",
    //            IsMultipleFiles = false,
    //            MinSize = 1,
    //            MaxSize = 15,     
    //        });
    //    }

    //    dbContext.SaveChanges();
    //}
}
