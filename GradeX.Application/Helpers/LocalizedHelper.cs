namespace GradeX.Application.Helpers
{
    /// <summary>
    /// Provides helper methods for selecting localized values (Arabic / English)
    /// based on the current application language.
    /// </summary>
    public static class LocalizedHelper
    {
        /// <summary>
        /// Selects the appropriate value based on the current language.
        /// Returns English value if the language is English; otherwise returns Arabic value.
        /// </summary>
        /// <param name="lang">Current application language</param>
        /// <param name="ar">Arabic value</param>
        /// <param name="en">English value</param>
        /// <returns>Localized string based on language</returns>
        public static string? Localize(this AppLanguage lang, string? ar, string? en)
        {
            return lang == AppLanguage.English ? en : ar;
        }
    }
}