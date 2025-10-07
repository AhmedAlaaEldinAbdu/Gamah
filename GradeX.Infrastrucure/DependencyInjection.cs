using Ardalis.GuardClauses;
using GradeX.Infrastructure.Data;
using GradeX.Infrastructure.Data.Interceptors;
using GradeX.Infrastructure.Repostories;
using GradeX.Infrastructure.Services;
using GradeX.Infrastructure.UnitOfWorks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace GradeX.Infrastructure;

public static class DependencyInjection
{
    public static void AddInfrastructureServices(this IHostApplicationBuilder builder)
    {
        var connectionString = builder.Configuration.GetConnectionString("GradeXDb");
        Guard.Against.Null(connectionString, message: "Connection string 'GradeXDb' not found.");

        builder.Services.AddScoped<ISaveChangesInterceptor, AuditableEntityInterceptor>();
        builder.Services.AddScoped<ISaveChangesInterceptor, DispatchDomainEventsInterceptor>();

        builder.Services.AddDbContext<GradeXDbContext>((sp, options) =>
        {
            options.AddInterceptors(sp.GetServices<ISaveChangesInterceptor>());
            options.UseSqlServer(connectionString);
            options.EnableSensitiveDataLogging(true);
            options.UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking);
        });


        builder.Services.AddScoped<IGradeXDbContext>(provider => provider.GetRequiredService<GradeXDbContext>());

        //builder.Services.AddScoped<IPdfService, Services.PdfService>();

        builder.Services.AddScoped<IQRCodeService, QRCodeService>();
        builder.Services.AddScoped(typeof(IUnitOfWork), typeof(UnitOfWork));
        builder.Services.AddScoped(typeof(IGRepository<>), typeof(GRepository<>));


    }
}
