using GradeX.Application.Common.Response;
namespace GradeX.Application.Common.Behaviours
{

    public class ValidationMBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
        where TResponse : class
    {
        private readonly IEnumerable<IValidator<TRequest>> _validators;

        public ValidationMBehavior(IEnumerable<IValidator<TRequest>> validators)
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
                    .Select(f => new ValidationError
                    {
                        PropertyName = f.PropertyName.Contains(".")
                                    ? f.PropertyName.Split('.').Last()
                                    : f.PropertyName,
                        ErrorMessage = f.ErrorMessage
                    })
                    .ToList();

                var resultType = typeof(TResponse);
                if (resultType.IsGenericType && resultType.GetGenericTypeDefinition() == typeof(ResponseResult<>))
                {
                    var invalidMethod = resultType.GetMethod("Invalid", new[] { typeof(List<ValidationError>), typeof(string) });
                    if (invalidMethod != null)
                    {
                        return (TResponse)invalidMethod.Invoke(null, new object[] { validationErrors, validationErrors.Select(x=>x.ErrorMessage).FirstOrDefault()})!;
                    }
                }
            }

            return await next();
        }
    }

}
