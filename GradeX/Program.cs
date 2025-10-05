using GradeX.Api.Extensions;
using GradeX.Application;
using GradeX.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        policy =>
        {
            policy.AllowAnyOrigin()
                  .AllowAnyMethod()
                  .AllowAnyHeader();
        });
});


builder.Services.AddSwaggerGen(); 
builder.Services.AddControllers();

// Add  Custom Builder Handler.
builder.UseCustomBuilderHandler();

builder.Services.AddEndpointsApiExplorer();

builder.AddApplicationServices();

builder.AddInfrastructureServices();

var app = builder.Build();



// Configure the HTTP request pipeline.

app.UseCors("AllowAll");

if (app.Environment.IsDevelopment())
{
    app.UseSwagger(); 
    app.UseSwaggerUI(); 
}

// Redirect root URL to Swagger UI
app.Use(async (context, next) =>
    {
        if (context.Request.Path == "/")
        {
            context.Response.Redirect("/swagger");
            return;
        }
        await next();
    });


app.Use(async (context, next) =>
{
    if (context.Request.Method == "OPTIONS")
    {
        context.Response.StatusCode = 200;
        await context.Response.CompleteAsync();
        return;
    }
    await next();
});

app.UseStaticFiles(); // Enable serving files from wwwroot
 
//Custom Middlewares 
app.UseCustomMiddlewaresHandler();
app.ApplyAutoMigration();
app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
