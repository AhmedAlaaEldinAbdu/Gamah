
using Microsoft.Extensions.Localization;

namespace GradeX.Application.Common.Response.Exceptions
{
    /// <summary>
    /// Represents an exception thrown when a requested resource is not found.
    /// </summary>
    public class UnauthenticatedException : ApplicationException
    {
        public UnauthenticatedException(string message,
            IStringLocalizer<SharedResource> _localizer,
            List<details>? errorDetails = null)
            : base(
                Status.Unauthorized,
                new Error(
                    _localizer[message],
                    code: "UNAUTHENTICATED",
                    type: "AuthenticationError",
                    details: errorDetails ?? new List<details>()
                )
            )
        {
        }
    }
}

