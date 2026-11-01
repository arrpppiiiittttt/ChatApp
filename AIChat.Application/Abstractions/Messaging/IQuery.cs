namespace AIChat.Application.Abstractions.Messaging;

using MediatR;

public interface IQuery<TResponse> : IRequest<Result<TResponse>>
{
}
