using FluentValidation;
using MediatR;
using Microsoft.Extensions.Hosting;
using GradeX.Application.Services;
using Rega.GradeX.Application.Common.Behaviours;
using Rega.Rega.GradeX.Application.Common.Interfaces;
using System.Reflection;
using Microsoft.Extensions.DependencyInjection;
using GradeX.Application.Common.Interfaces;


namespace GradeX.Application
{
    public static class DependencyInjection
    {
        public static void AddApplicationServices(this IHostApplicationBuilder builder)
        {

            builder.Services.AddAutoMapper(Assembly.GetExecutingAssembly());

            builder.Services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());

            builder.Services.AddMediatR(cfg =>
            {
                cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly());
                cfg.AddBehavior(typeof(IPipelineBehavior<,>), typeof(UnhandledExceptionBehaviour<,>));
                cfg.AddBehavior(typeof(IPipelineBehavior<,>), typeof(ValidationBehaviour<,>));
                cfg.AddBehavior(typeof(IPipelineBehavior<,>), typeof(PerformanceBehaviour<,>));
            });
            builder.Services.AddHttpContextAccessor();

            builder.Services.AddScoped<ICurrentUser, CurrentUser>();
           

        }
    }
}