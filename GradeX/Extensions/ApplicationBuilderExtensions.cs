using FluentValidation;
//using Rega.Common;
//using Rega.Common.Minio;
//using Rega.Common.Notification.Interfaces;
//using Rega.Common.RegaLogger;
using GradeX.Api.Middlewares;
using GradeX.Domain.Entities.UserManagement;
using GradeX.Infrastructure.Data;
using GradeX.Infrastructure.Identity.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
//using Rega.Redis;

namespace GradeX.Api.Extensions;

public static class ApplicationBuilderExtensions
{
    /// <summary>
    /// Configures custom middlewares for the application pipeline.
    /// </summary>
    /// <param name="app">The application builder instance.</param>
    public static void UseCustomMiddlewaresHandler(this IApplicationBuilder app)
    {
        app.UseMiddleware<ExceptionHandlingMiddleware>();
        app.UseMiddleware<Auth0UserMiddleware>(); 
        //app.UseMiddleware<AllowSpecificOriginsMiddleware>();
   //     app.UseMiddleware<ResultWrapperMiddleware>();
    }

    /// <summary>
    /// Configures MVC and model validation settings.
    /// </summary>
    /// <param name="services">The service collection.</param>
    private static void ConfigureMvcAndValidation(IServiceCollection services)
    {
     
        services.Configure<ApiBehaviorOptions>(options =>
        {
            options.SuppressModelStateInvalidFilter = true;
        });
    }

    /// <summary>
    /// Configures identity and authentication services.
    /// </summary>
    /// <param name="services">The service collection.</param>
    private static void ConfigureIdentityServices(IServiceCollection services)
    {
        services.AddIdentity<ApplicationUser, ApplicationRole>()
            .AddEntityFrameworkStores<GradeXDbContext>()
            .AddDefaultTokenProviders();

        services.AddScoped<UserManager<ApplicationUser>>();
        services.AddScoped<RoleManager<ApplicationRole>>();
      //  services.AddScoped<INotificationService, NotificationService>();
    }

    /// <summary>
    /// Configures authentication and authorization using JWT.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <param name="configuration">The application configuration.</param>
    //private static void ConfigureAuthentication(IServiceCollection services, IConfiguration configuration)
    //{
    //    var domain = "https://authentik.rega.gov.sa/application/o/registerlicense/";
    //    var audience = "zMHHLsX0IOBph8Zhg4cp3MhvgU7KGEuvzzAssnVE";

    //    services.AddAuthentication(options =>
    //    {
    //        options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    //        options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    //    }).AddJwtBearer(options =>
    //    {
    //        options.Authority = domain;
    //        options.Audience = audience;
    //    });
    //}

    /// <summary>
    /// Configures application logging.
    /// </summary>
    /// <param name="hostBuilder">The host builder.</param>
    /// <param name="configuration">The application configuration.</param>
    private static void ConfigureLogging(ConfigureHostBuilder hostBuilder, IConfiguration configuration)
    {
       // hostBuilder.UseLogging(configuration, "Your Application Name");
    }

    /// <summary>
    /// Configures Swagger for API documentation.
    /// </summary>
    /// <param name="services">The service collection.</param>
    private static void ConfigureSwagger(IServiceCollection services)
    {
        /*
        services.AddSwaggerGen(c =>
        {
            c.SwaggerDoc("v1", new OpenApiInfo { Title = "Auth0SwaggerIntegration", Version = "v1" });
            c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                Name = "Authorization",
                Type = SecuritySchemeType.Http,
                Scheme = "Bearer",
                BearerFormat = "JWT",
                In = ParameterLocation.Header,
                Description = "Enter 'Bearer' [space] and then your token.\nExample: \"Bearer eyJhb...\"",
            });
            c.AddSecurityRequirement(new OpenApiSecurityRequirement
            {
                {
                    new OpenApiSecurityScheme
                    {
                        Reference = new OpenApiReference
                        {
                            Type = ReferenceType.SecurityScheme,
                            Id = "Bearer"
                        }
                    },
                    Array.Empty<string>()
                }
            });
        });

        */
    }

    /// <summary>
    /// Configures additional services such as Redis, MinIO, and custom logging.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <param name="configuration">The application configuration.</param>
    private static void ConfigureAdditionalServices(IServiceCollection services, IConfiguration configuration)
    {
       // services.AddRegaRedisCache(configuration);
       // services.AddMinioFileService(configuration);
      //  services.AddSingleton<IRegaLogger, RegaLogger>();
        services.AddSingleton<IConfiguration>(configuration);
        services.AddValidatorsFromAssemblies([typeof(IGradeXDbContext).Assembly]);
    }

    /// <summary>
    /// Configures services and settings for the application during startup.
    /// </summary>
    /// <param name="builder">The web application builder instance.</param>
    public static void UseCustomBuilderHandler(this WebApplicationBuilder builder)
    {
        ConfigureMvcAndValidation(builder.Services);
        ConfigureIdentityServices(builder.Services);
     //   ConfigureAuthentication(builder.Services, builder.Configuration);
        ConfigureLogging(builder.Host, builder.Configuration);
        ConfigureSwagger(builder.Services);
        ConfigureAdditionalServices(builder.Services, builder.Configuration);
    }
    public static async Task ApplyAutoMigrationAsync(this WebApplication app)
    {
        using (var serviceScope = app.Services.CreateScope())
        {
            var dbContext = serviceScope.ServiceProvider.GetRequiredService<GradeXDbContext>();
            var serviceProvider = serviceScope.ServiceProvider;
            if (!serviceScope.ServiceProvider.GetService<GradeXDbContext>().AllMigrationsApplied())
            {
                serviceScope.ServiceProvider.GetService<GradeXDbContext>().Migrate();
            }
            var configuration = serviceScope.ServiceProvider.GetRequiredService<IConfiguration>();
            var logger = serviceScope.ServiceProvider.GetRequiredService<ILogger<GradeXDbContextSeeding>>();
            var env = serviceScope.ServiceProvider.GetRequiredService<IWebHostEnvironment>();


            await GradeXDbContextSeeding.SeedData(
                dbContext,
                env.ContentRootPath,
                configuration,
                logger
            );
        }
    }
}
