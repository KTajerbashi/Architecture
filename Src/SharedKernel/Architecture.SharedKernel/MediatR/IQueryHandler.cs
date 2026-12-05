using Architecture.SharedKernel;

namespace Architecture.SharedKernel.MediatR;

public interface IQueryHandler<TQuery, TRes> : IRequestHandler<TQuery, TRes>
    where TQuery : Query<TRes>
{
}

public abstract class QueryHandler<TQuery, TRes> : IQueryHandler<TQuery, TRes>
    where TQuery : Query<TRes>
{
    protected readonly ProviderService Provider;
    protected QueryHandler(ProviderService provider)
    {
        Provider = provider;
    }

    public abstract Task<TRes> Handle(TQuery request, CancellationToken cancellationToken);
}
