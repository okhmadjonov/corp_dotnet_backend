using DS.Application.Interfaces;
using MediatR;
using Serilog;

namespace DS.Application.Common.Behaviors
{
    public class LoggingBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse> where TRequest : IRequest<TResponse>
    {
        private readonly ICurrentUserService _currentUserService;

        public LoggingBehavior(ICurrentUserService currentUserService)
        {
            _currentUserService = currentUserService;
        }

        public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
        {
            var requestName = typeof(TRequest).Name;
            var userId = _currentUserService.UserId;

            // parol, token va fayl oqimlari logga tushmasin
            if (request is ISensitiveRequest)
                Log.Information("DS Request: {Name} {@UserId}", requestName, userId);
            else
                Log.Information("DS Request: {Name} {@UserId} {@Request}", requestName, userId, request);

            return await next();
        }
    }
}
