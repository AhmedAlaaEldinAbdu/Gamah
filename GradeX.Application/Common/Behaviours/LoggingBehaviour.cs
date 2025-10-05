using MediatR.Pipeline;
using Microsoft.Extensions.Logging;
using Rega.Rega.GradeX.Application.Common.Interfaces;

namespace Rega.GradeX.Application.Common.Behaviours;

public class LoggingBehaviour<TRequest> : IRequestPreProcessor<TRequest> where TRequest : notnull
{
    private readonly ILogger _logger;
    private readonly ICurrentUser _user;

    public LoggingBehaviour(ILogger<TRequest> logger, ICurrentUser user)
    {
        _logger = logger;
        _user = user;
    }

    public async Task Process(TRequest request, CancellationToken cancellationToken)
    {
        var requestName = typeof(TRequest).Name;
        var userId = _user.Id;
        string userName = _user.UserName ?? string.Empty;

        _logger.LogInformation("GradeX Request: {Name} {@UserId} {@UserName} {@Request}",
            requestName, userId, userName, request);
    }
}
