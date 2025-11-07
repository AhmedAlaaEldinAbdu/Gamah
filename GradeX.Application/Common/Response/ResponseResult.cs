using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GradeX.Application.Common.Response
{
    
        public class ResponseResult<T>
        {
        public T? Data { get; set; }
        public bool IsSuccess { get; set; }
            public string Message { get; set; } = string.Empty;
            public List<ValidationError>? ValidationErrors { get; set; }

            // ✅ نجاح
            public static ResponseResult<T> Success(T data, string message = "SUCCESS")
            {
                return new ResponseResult<T>
                {
                    IsSuccess = true,
                    Message = message,
                    Data = data
                };
            }

            // ❌ فشل عام
            public static ResponseResult<T> Error(string message)
            {
                return new ResponseResult<T>
                {
                    IsSuccess = false,
                    Message = message
                };
            }

            // ❌ أخطاء تحقق (Validation)
            public static ResponseResult<T> Invalid(List<ValidationError> errors, string message = "VALIDATION_FAILED")
            {
                return new ResponseResult<T>
                {
                    IsSuccess = false,
                    Message = message,
                    ValidationErrors = errors
                };
            }
        }

        public class ValidationError
        {
            public string PropertyName { get; set; } = string.Empty;
            public string ErrorMessage { get; set; } = string.Empty;
        }
    }


