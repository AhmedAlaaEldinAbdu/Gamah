using Microsoft.AspNetCore.Http;

namespace GradeX.Application.Helpers.UploadHelper
{
    public class UrlHelperService
    {
        private readonly IHttpContextAccessor _accessor;

        public UrlHelperService(IHttpContextAccessor accessor)
        {
            _accessor = accessor;
        }

        public string ToFullUrl(string relativePath)
        {
            if (string.IsNullOrWhiteSpace(relativePath))
                return string.Empty;

            //Normalize old & new paths
            relativePath = relativePath
                .Replace("\\", "/")
                .Replace("wwwroot/", "")
                .TrimStart('/');

            var request = _accessor.HttpContext!.Request;
            return $"{request.Scheme}://{request.Host}/{relativePath}";
        }

    }
}
