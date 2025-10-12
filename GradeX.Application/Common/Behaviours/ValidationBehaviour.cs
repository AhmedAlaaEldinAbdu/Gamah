using Ardalis.Result;
using FluentValidation;

public class ValidationBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    private readonly IEnumerable<IValidator<TRequest>> _validators;

    public ValidationBehavior(IEnumerable<IValidator<TRequest>> validators)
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
        var validationResults = await Task.WhenAll(
            _validators.Select(v => v.ValidateAsync(context, cancellationToken))
        );

        var failures = validationResults
            .SelectMany(r => r.Errors)
            .Where(f => f != null)
            .ToList();

        if (failures.Count > 0)
        {
            var errorMessages = failures.Select(f => f.ErrorMessage).ToList();

            // إنشاء ValidationErrors
            var validationErrors = errorMessages.Select(msg => new ValidationError
            {
                ErrorMessage = msg
            }).ToList();

            // ✅ Result<T> with generic type
            if (typeof(TResponse).IsGenericType &&
                typeof(TResponse).GetGenericTypeDefinition() == typeof(Ardalis.Result.Result<>))
            {
                var resultType = typeof(Ardalis.Result.Result<>).MakeGenericType(typeof(TResponse).GetGenericArguments()[0]);
                var invalidMethod = resultType.GetMethod("Invalid", new[] { typeof(List<ValidationError>) });

                if (invalidMethod != null)
                {
                    var result = invalidMethod.Invoke(null, new object[] { validationErrors });
                    return (TResponse)result!;
                }
            }

            // ✅ Result بدون Generic
            if (typeof(TResponse) == typeof(Ardalis.Result.Result))
            {
                return (TResponse)(object)Ardalis.Result.Result.Invalid(validationErrors);
            }

            throw new ValidationException(failures);
        }

        return await next();
    }
}