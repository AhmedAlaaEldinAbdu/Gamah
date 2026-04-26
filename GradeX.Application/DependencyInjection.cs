using GradeX.Application.Common.Behaviours;
using GradeX.Application.Features.TermsAndConditions.TermsProviderHelper;
using GradeX.Application.Helpers.Notifications;
using GradeX.Application.Helpers.Services;
using GradeX.Infrastructure.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Rega.GradeX.Application.Common.Behaviours;
using Services.SharedServices.Auth;
using System.Reflection;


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
                cfg.AddBehavior(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
                cfg.AddBehavior(typeof(IPipelineBehavior<,>), typeof(ValidationMBehavior<,>));
                cfg.AddBehavior(typeof(IPipelineBehavior<,>), typeof(ValidationTeacherBehavior<,>));
                cfg.AddBehavior(typeof(IPipelineBehavior<,>), typeof(PerformanceBehaviour<,>));
            });
            builder.Services.AddHttpContextAccessor();

            builder.Services.AddScoped<ICurrentUser, CurrentUser>();
            builder.Services.AddScoped<IOTPService, OTPService>();
            builder.Services.AddScoped<IUserRegistration, UserRegistration>();
            builder.Services.AddScoped<ILoginService, LoginService>();
            builder.Services.AddScoped<ITokenService, TokenService>();
            builder.Services.AddScoped<IPasswordService, PasswordService>();

            builder.Services.AddScoped<IUploadService, UploadService>();
            builder.Services.AddScoped<UrlHelperService>();

            builder.Services.AddScoped<ITermsProvider, TermsProvider>();
            builder.Services.AddSingleton<IClientLocationService, ClientLocationService>();
            builder.Services.AddScoped<ICurrentLanguage, CurrentLanguage>();

            builder.Services.AddScoped<IPdfService, PdfService>();
            builder.Services.AddScoped<IQRCodeService, QRCodeService>();

            builder.Services.AddScoped<IFCMNotificationService, FCMNotificationService>();
            builder.Services.AddScoped<IDeviceTokenService, DeviceTokenService>();

            builder.Services.AddScoped<IEmailService, EmailService>();

            builder.Services.AddScoped<IHangfireJobService, HangfireJobService>();
        }
    }
}