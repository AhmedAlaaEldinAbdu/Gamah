// =============================
// ✅ Configure Serilog (top-level)
// =============================


using GradeX.Application.Helpers.Interface;
using Hangfire.SqlServer;

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .WriteTo.File(
        Path.Combine(AppContext.BaseDirectory, "logs", "Log.txt"),
        rollingInterval: RollingInterval.Day)
    .CreateLogger();

try
{
    Log.Information("Starting up application");

    var builder = WebApplication.CreateBuilder(args);

    // Use Serilog for all app logging
    builder.Host.UseSerilog();

    // =============================
    // ✅ Database Context
    // =============================
    builder.Services.AddDbContext<GradeXDbContext>(options =>
    {
        options.UseLazyLoadingProxies()
               .UseSqlServer(builder.Configuration.GetConnectionString("GradeXDb"));
        options.EnableSensitiveDataLogging(true);
    });


    // =============================
    // ✅ HangFire Configration
    // =============================
    builder.Services.AddHangfire(config =>
    {
        config.SetDataCompatibilityLevel(CompatibilityLevel.Version_170)
              .UseSimpleAssemblyNameTypeSerializer()
              .UseRecommendedSerializerSettings()
              .UseSqlServerStorage(
                  builder.Configuration.GetConnectionString("GradeXDb"),
                  new SqlServerStorageOptions
                  {
                      CommandBatchMaxTimeout = TimeSpan.FromMinutes(5),
                      SlidingInvisibilityTimeout = TimeSpan.FromMinutes(5),
                      QueuePollInterval = TimeSpan.Zero,
                      UseRecommendedIsolationLevel = true,
                      DisableGlobalLocks = true,
                      PrepareSchemaIfNecessary = true,   
                      SchemaName = "HangFire"
                  });
    });

    builder.Services.AddHangfireServer();

    // =============================
    // ✅ Enable CORS
    // =============================
    builder.Services.AddCors(options =>
    {
        options.AddPolicy("AllowAll",
            policy => policy.AllowAnyOrigin()
                            .AllowAnyMethod()
                            .AllowAnyHeader());
    });

    // =============================
    // ✅ Controllers & JSON Options
    // =============================
    builder.Services.AddControllers();
    builder.Services.ConfigureHttpJsonOptions(options =>
    {
        options.SerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
    });
    builder.Services.Configure<Microsoft.AspNetCore.Http.Json.JsonOptions>(options =>
    {
        options.SerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
    });

    // =============================
    // ✅ Swagger + JWT Definition
    // =============================
    builder.Services.AddEndpointsApiExplorer();
    #region Swagger
    builder.Services.AddSwaggerGen(c =>
    {
        c.SwaggerDoc("v1", new OpenApiInfo
        {
            Version = "v1",
            Title = "Gradex APIs Reference",
        });

        c.AddSecurityDefinition(
        "token",
        new OpenApiSecurityScheme
        {
            Type = SecuritySchemeType.Http,
            BearerFormat = "JWT",
            Scheme = "Bearer",
            In = ParameterLocation.Header,
            Name = HeaderNames.Authorization
        }
            );
        c.AddSecurityRequirement(
        new OpenApiSecurityRequirement
        {
            {
                new OpenApiSecurityScheme
                {
                    Reference = new OpenApiReference
                    {
                        Type = ReferenceType.SecurityScheme,
                         Id = "token"
                    },
                },
                Array.Empty<string>()
            }
        });
    });
    #endregion
    builder.Services.AddSwaggerGen();
    // =============================
    // ✅ JWT Authentication
    // =============================
    var jwtSettingsSection = builder.Configuration.GetSection("JwtSettings");

    builder.Services.Configure<JwtSettings>(jwtSettingsSection);
    var jwtSettings = jwtSettingsSection.Get<JwtSettings>();
    var key = Encoding.UTF8.GetBytes(jwtSettings.Key);

    builder.Services.AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtSettings.Issuer,
            ValidAudience = jwtSettings.Audience,
            IssuerSigningKey = new SymmetricSecurityKey(key)
        };
    });

    var path = builder.Configuration["Firebase:CredentialsPath"];

    FirebaseApp.Create(new AppOptions()
    {
        Credential = GoogleCredential.FromFile("Firebase/gradex-8ee7d-firebase-adminsdk-fbsvc-98d2048a98.json")
    });

    // =============================
    // ✅ Custom Builder Extensions
    // =============================
    builder.UseCustomBuilderHandler();
    builder.AddApplicationServices();
    builder.AddInfrastructureServices();
    builder.Services.AddLocalizationOptions();

    var app = builder.Build();

    // =============================
    // ✅ Middleware Pipeline
    // =============================

    app.UseSwagger();
    app.UseSwaggerUI();
    app.UseHangfireDashboard("/hangfire");

    // ------------------------
    // Recurring Jobs
    app.AddRecurringJobs(); 


    // Redirect root to swagger
    app.Use(async (context, next) =>
    {
        if (context.Request.Path == "/")
        {
            context.Response.Redirect("/swagger");
            return;
        }
        await next();
    });

    #region Localization Middleware
    var localization = app.Services.GetService<IOptions<RequestLocalizationOptions>>();
    app.UseRequestLocalization(localization.Value);
    #endregion

    app.UseHttpsRedirection();
    app.UseStaticFiles();
    app.UseRouting();
    app.UseCors("AllowAll");
    app.UseAuthentication();
    app.UseAuthorization();

    // Custom middlewares
    app.UseCustomMiddlewaresHandler();
    app.ApplyAutoMigrationAsync();

    // Controllers
    app.MapControllers();

    app.Run();

    Log.Information("Application started successfully");
}
catch (Exception ex)
{
    // Logs any startup failure
    Log.Fatal(ex, "Application terminated unexpectedly");
}
finally
{
    // Ensures logs are flushed before process exits
    Log.CloseAndFlush();
}
