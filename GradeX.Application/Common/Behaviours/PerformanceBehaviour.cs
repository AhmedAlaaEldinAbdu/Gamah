using System.Diagnostics;
using Microsoft.Extensions.Logging;
using Rega.Rega.GradeX.Application.Common.Interfaces;
using MediatR;

namespace Rega.GradeX.Application.Common.Behaviours;

public class PerformanceBehaviour<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse> where TRequest : notnull
{
    private readonly Stopwatch _timer;
    private readonly ILogger<TRequest> _logger;
    private readonly ICurrentUser _user;

    public PerformanceBehaviour(
        ILogger<TRequest> logger,
        ICurrentUser user)
    {
        _timer = new Stopwatch();

        _logger = logger;
        _user = user;
    }

    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        _timer.Start();

        var response = await next();

        _timer.Stop();

        var elapsedMilliseconds = _timer.ElapsedMilliseconds;

        if (elapsedMilliseconds > 2000)
        {
            var requestName = typeof(TRequest).Name;
            var userId = _user.Id;
            var userName = _user.UserName ?? string.Empty;

            _logger.LogWarning("GradeX Long Running Request: {Name} ({ElapsedMilliseconds} milliseconds) {@UserId} {@UserName} {@Request}",
                requestName, elapsedMilliseconds, userId, userName, request);
        }

        return response;
    }
}
