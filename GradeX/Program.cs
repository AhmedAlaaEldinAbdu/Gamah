using GradeX.Api.Extensions;
using GradeX.Application;
using GradeX.Application.Features.UserManagement.Users.Commands.Dto;
using GradeX.Infrastructure;
using GradeX.Infrastructure.Data;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Http.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Microsoft.Net.Http.Headers;
using Microsoft.OpenApi.Models;
using Serilog;
using System.Text;
using System.Text.Json;

// =============================
// ✅ Configure Serilog (top-level)
// =============================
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
    builder.Services.Configure<JsonOptions>(options =>
    {
        options.SerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
    });

    // =============================
    // ✅ Swagger + JWT Definition
    // =============================
    builder.Services.AddEndpointsApiExplorer();
    //builder.Services.AddSwaggerGen(c =>
    //{
    //    c.SwaggerDoc("v1", new() { Title = "Gradex APIs Refernce", Version = "v1" });

    //    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    //    {
    //        Description = "JWT Authorization header using the Bearer scheme.",
    //        Name = "Authorization",
    //        In = ParameterLocation.Header,
    //        Type = SecuritySchemeType.Http,
    //        Scheme = "bearer",
    //        BearerFormat = "JWT"
    //    });

    //    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    //    {
    //        {
    //            new OpenApiSecurityScheme
    //            {
    //                Reference = new OpenApiReference
    //                {
    //                    Type = ReferenceType.SecurityScheme,
    //                    Id = "Bearer"
    //                },
    //                Scheme = "bearer",
    //                Name = "Authorization",
    //                In = ParameterLocation.Header
    //            },
    //            Array.Empty<string>()
    //        }
    //    });
    //});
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

    // =============================
    // ✅ Custom Builder Extensions
    // =============================
    builder.UseCustomBuilderHandler();
    builder.AddApplicationServices();
    builder.AddInfrastructureServices();

    var app = builder.Build();

    // =============================
    // ✅ Middleware Pipeline
    // =============================

    //if (app.Environment.IsDevelopment())
    //{
    app.UseSwagger();
    app.UseSwaggerUI();
    //}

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
