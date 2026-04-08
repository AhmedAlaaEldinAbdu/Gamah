namespace GradeX.Application.Helpers
{
    /// <summary>
    /// Provides extension methods for converting application language
    /// into standardized language codes used in files, APIs, and system operations.
    /// </summary>
    public static class LanguageCodeExtensions
    {
        /// <summary>
        /// Converts the application language enum into a language code (e.g., "ar", "en").
        /// This is typically used for file naming, API communication, or system-level operations.
        /// </summary>
        /// <param name="lang">Current application language</param>
        /// <returns>Language code string (e.g., "ar" or "en")</returns>
        public static string ToCode(this AppLanguage lang)
        {
            return lang switch
            {
                AppLanguage.English => "en",
                _ => "ar"
            };
        }
    }
}