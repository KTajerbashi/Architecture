
namespace Architecture.SharedKernel.MediatR;

public interface ICommand : IRequest { }
public abstract class Command : ICommand { }
public interface ICommand<TRes> : IRequest<TRes> { }
public abstract class Command<TRes> : ICommand<TRes> { }

