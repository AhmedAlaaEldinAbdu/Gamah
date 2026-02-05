namespace GradeX.Application.Helpers
{
    public static class LocalizedHelper
    {
        public static string? Localize(this AppLanguage lang, string? ar, string? en)
        {
            return lang == AppLanguage.English ? en : ar;
        }
    }
}
