using Ardalis.GuardClauses;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using GradeX.Application.Common.Interfaces;
using GradeX.Infrastructure.Data;
using GradeX.Infrastructure.Data.Interceptors;
using GradeX.Infrastructure.Services;
using Rega.GradeX.Application.Common.Interfaces;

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


    }
}
