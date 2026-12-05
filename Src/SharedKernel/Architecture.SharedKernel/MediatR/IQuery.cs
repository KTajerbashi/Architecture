namespace Architecture.SharedKernel.MediatR;

public interface IQuery<TRes> : IRequest<TRes> { }
public abstract class Query<TRes> : IQuery<TRes> { }
public abstract class QueryList<TRes> : Query<List<TRes>> { }
