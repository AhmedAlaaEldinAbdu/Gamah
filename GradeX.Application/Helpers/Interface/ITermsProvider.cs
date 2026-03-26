namespace GradeX.Application.Features.TermsAndConditions.TermsProviderHelper
{
    public interface ITermsProvider
    {
        string GetTermsHtml(string countryCode, AppLanguage lang);
    }
}