using Architecture.SharedKernel.UnitOfWork;

namespace Architecture.SharedKernel.MediatR;

public abstract class IEventDomainHandler<TEvent>(ProviderService Provider, IUnitOfWork UnitOfWork) : INotificationHandler<TEvent>
    where TEvent : IEventDomain
{
    public abstract Task Handle(TEvent notification, CancellationToken cancellationToken);
}
