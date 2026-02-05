using Microsoft.AspNetCore.Hosting;

namespace GradeX.Application.Features.TermsAndConditions.TermsProviderHelper
{
    public class TermsProvider(IWebHostEnvironment _env) : ITermsProvider
    {
        public string GetTermsHtml(string countryCode, string lang)
        {
            var fileName = GetFileName(countryCode, lang);

            var filePath = Path.Combine(
                _env.WebRootPath,
                "TermsParent",
                fileName
            );

            if (!File.Exists(filePath))
                return "<h1>Terms not available</h1>";

            return File.ReadAllText(filePath);
        }

        private static string GetFileName(string countryCode, string lang)
        {
            countryCode = countryCode?.ToUpper() ?? "DEFAULT";
            lang = lang?.ToLower() ?? "en";

            return (countryCode, lang) switch
            {
                ("EG", "ar") => "terms-EG-ar.html",
                ("EG", "en") => "terms-EG.html",
                ("SA", "ar") => "terms-SA-ar.html",
                ("SA", "en") => "terms-SA.html",
                (_, "ar") => "terms-default-ar.html",
                (_, _) => "terms-default.html"
            };
        }
    }
}