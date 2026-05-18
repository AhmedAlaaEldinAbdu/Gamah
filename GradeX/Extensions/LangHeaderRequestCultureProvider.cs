using Microsoft.AspNetCore.Localization;

namespace GradeX.Extensions
{
    public class LangHeaderRequestCultureProvider : RequestCultureProvider
    {
        public override Task<ProviderCultureResult?> DetermineProviderCultureResult(HttpContext httpContext)
        {
            if (httpContext.Request.Headers.TryGetValue("lang", out var lang))
            {
                var culture = lang.ToString().Trim();

                if (string.Equals(culture, "en", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(culture, "ar", StringComparison.OrdinalIgnoreCase))
                {
                    return Task.FromResult<ProviderCultureResult?>(
                        new ProviderCultureResult(culture, culture)
                    );
                }
            }
            return Task.FromResult<ProviderCultureResult?>(
                new ProviderCultureResult("en", "en")
            );
        }
    }
}