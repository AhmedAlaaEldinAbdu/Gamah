using GradeX.Domain.Enums;     
using GradeX.Infrastructure.Interfaces;
using Microsoft.AspNetCore.Http;

public class CurrentLanguage(IHttpContextAccessor _httpContextAccessor) : ICurrentLanguage
{
    public AppLanguage Language
    {
        get
        {
            var langHeader = _httpContextAccessor.HttpContext?
                .Request.Headers["lang"]
                .ToString()
                .Trim()
                .ToLower();

            return langHeader switch
            {
                "en" => AppLanguage.English,
                "ar" => AppLanguage.Arabic,
                _ => AppLanguage.Arabic
            };
        }
    }
}