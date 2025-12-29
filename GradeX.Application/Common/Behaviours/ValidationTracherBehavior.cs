using GradeX.Application.Common.Response;
namespace GradeX.Application.Common.Behaviours
{

    public class ValidationTracherBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
        where TResponse : class
    {
        private readonly IEnumerable<IValidator<TRequest>> _validators;

        public ValidationTracherBehavior(IEnumerable<IValidator<TRequest>> validators)
        {
            _validators = validators;
        }

        public async Task<TResponse> Handle(
            TRequest request,
            RequestHandlerDelegate<TResponse> next,
            CancellationToken cancellationToken)
        {
            if (!_validators.Any())
                return await next();

            var context = new ValidationContext<TRequest>(request);
            var results = await Task.WhenAll(_validators.Select(v => v.ValidateAsync(context, cancellationToken)));
            var failures = results.SelectMany(r => r.Errors).Where(f => f != null).ToList();

            if (failures.Count != 0)
            {
                var validationErrors = failures
                    .Select(f => new details
                    {
                        parameter = f.PropertyName.Contains(".")
                                    ? f.PropertyName.Split('.').Last()
                                    : f.PropertyName,
                        message = f.ErrorMessage
                    })
                    .ToList();

                var resultType = typeof(TResponse);
                if (resultType.IsGenericType && resultType.GetGenericTypeDefinition() == typeof(TeacherResponseResult<>))
                {
                    //var invalidMethod = resultType.GetMethod("Invalid", new[] { typeof(List<details>), typeof(string) });
                    //if (invalidMethod != null)
                    //{
                        throw new GradeX.Application.Common.Response.Exceptions.ValidationException(validationErrors);
                    //}
                }
            }

            return await next();
        }
    }

}
