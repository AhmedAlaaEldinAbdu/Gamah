using GradeX.Extensions;
using Microsoft.AspNetCore.Localization;
using System.Globalization;

public static class Localization
{
    public static void AddLocalizationOptions(this IServiceCollection services)
    {
        services.AddLocalization(opt =>
        {
            opt.ResourcesPath = "";
        });

        services.Configure<RequestLocalizationOptions>(options =>
        {
            var supportedCultures = new List<CultureInfo>
            {
                new CultureInfo("en"),
                new CultureInfo("en-US"),
                new CultureInfo("ar")
            };

            options.DefaultRequestCulture = new RequestCulture("ar");
            options.SupportedCultures = supportedCultures;
            options.SupportedUICultures = supportedCultures;

            options.RequestCultureProviders.Insert(0, new LangHeaderRequestCultureProvider());
        });
    }
}
