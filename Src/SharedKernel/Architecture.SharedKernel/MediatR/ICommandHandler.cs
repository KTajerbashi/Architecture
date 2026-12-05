using Architecture.SharedKernel.UnitOfWork;

namespace Architecture.SharedKernel.MediatR;

public interface ICommandHandler<TCommand> : IRequestHandler<TCommand>
    where TCommand : Command
{
}

public abstract class CommandHandler<TCommand>(ProviderService Provider, IUnitOfWork UnitOfWork) : ICommandHandler<TCommand>
    where TCommand : Command
{
    public abstract Task Handle(TCommand request, CancellationToken cancellationToken);
}

public interface ICommandHandler<TCommand, TRes> : IRequestHandler<TCommand, TRes>
    where TCommand : Command<TRes>
{
}
public abstract class CommandHandler<TCommand, TRes>(ProviderService Provider, IUnitOfWork UnitOfWork) : ICommandHandler<TCommand, TRes>
    where TCommand : Command<TRes>
{

    public abstract Task<TRes> Handle(TCommand request, CancellationToken cancellationToken);
}
