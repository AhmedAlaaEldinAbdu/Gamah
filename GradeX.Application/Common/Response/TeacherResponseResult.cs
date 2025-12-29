namespace GradeX.Application.Common.Response
{
    public class TeacherResponseResult<T>
    {
        public bool IsSuccess { get; private set; }
        public string Message { get; private set; } = string.Empty;

        public T? Data { get; private set; }

        public string? ErrorCode { get; private set; }
        public string? ErrorType { get; private set; }
        public List<ValidationError>? ValidationErrors { get; private set; }

        // ================= SUCCESS =================
        public static TeacherResponseResult<T> Success(T data, string message = "SUCCESS")
        {
            return new TeacherResponseResult<T>
            {
                IsSuccess = true,
                Message = message,
                Data = data
            };
        }

        // ================= VALIDATION =================
        public static TeacherResponseResult<T> ValidationError(
            List<ValidationError> errors,
            string message = "خطأ في التحقق من البيانات")
        {
            return new TeacherResponseResult<T>
            {
                IsSuccess = false,
                Message = message,
                ErrorCode = ApiErrorCodes.VALIDATION_ERROR,
                ErrorType = ApiErrorTypes.ValidationError,
                ValidationErrors = errors
            };
        }

        // ================= 401 =================
        public static TeacherResponseResult<T> UnAuthenticated(
            string message = "يجب تسجيل الدخول")
        {
            return new TeacherResponseResult<T>
            {
                IsSuccess = false,
                Message = message,
                ErrorCode = ApiErrorCodes.UNAUTHENTICATED,
                ErrorType = ApiErrorTypes.AuthenticationError
            };
        }

        // ================= 403 =================
        public static TeacherResponseResult<T> Forbidden(
            string message = "ليس لديك صلاحية")
        {
            return new TeacherResponseResult<T>
            {
                IsSuccess = false,
                Message = message,
                ErrorCode = ApiErrorCodes.FORBIDDEN,
                ErrorType = ApiErrorTypes.AuthorizationError
            };
        }

        // ================= 404 =================
        public static TeacherResponseResult<T> NotFound(
            string message = "العنصر غير موجود")
        {
            return new TeacherResponseResult<T>
            {
                IsSuccess = false,
                Message = message,
                ErrorCode = ApiErrorCodes.NOT_FOUND,
                ErrorType = ApiErrorTypes.NotFoundError
            };
        }

        // ================= 409 =================
        public static TeacherResponseResult<T> Conflict(
            string message = "البيانات موجودة بالفعل")
        {
            return new TeacherResponseResult<T>
            {
                IsSuccess = false,
                Message = message,
                ErrorCode = ApiErrorCodes.CONFLICT,
                ErrorType = ApiErrorTypes.ConflictError
            };
        }

        // ================= 429 =================
        public static TeacherResponseResult<T> RateLimited(
            string message = "طلبات كثيرة جدًا، حاول لاحقًا")
        {
            return new TeacherResponseResult<T>
            {
                IsSuccess = false,
                Message = message,
                ErrorCode = ApiErrorCodes.RATE_LIMITED,
                ErrorType = ApiErrorTypes.RateLimitError
            };
        }

        // ================= 500 =================
        public static TeacherResponseResult<T> ServerError(
            string message = "حدث خطأ غير متوقع")
        {
            return new TeacherResponseResult<T>
            {
                IsSuccess = false,
                Message = message,
                ErrorCode = ApiErrorCodes.SERVER_ERROR,
                ErrorType = ApiErrorTypes.ServerError
            };
        }
    }
    public class details
    {
        public string parameter { get; set; } = string.Empty;
        public string message { get; set; } = string.Empty;
    }
    public static class ApiErrorCodes
    {
        public const string VALIDATION_ERROR = "VALIDATION_ERROR";
        public const string UNAUTHENTICATED = "UNAUTHENTICATED";
        public const string FORBIDDEN = "FORBIDDEN";
        public const string NOT_FOUND = "NOT_FOUND";
        public const string CONFLICT = "CONFLICT";
        public const string RATE_LIMITED = "RATE_LIMITED";
        public const string SERVER_ERROR = "SERVER_ERROR";
    }

    // ================= ERROR TYPES =================
    public static class ApiErrorTypes
    {
        public const string ValidationError = "ValidationError";
        public const string AuthenticationError = "AuthenticationError";
        public const string AuthorizationError = "AuthorizationError";
        public const string NotFoundError = "NotFoundError";
        public const string ConflictError = "ConflictError";
        public const string RateLimitError = "RateLimitError";
        public const string ServerError = "ServerError";
    }
}
