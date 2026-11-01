using AIChat.Application.Abstractions.Messaging;

namespace AIChat.Application.Features.Chat.Commands;

public record StartChatSessionCommand(Guid UserId, string Title) : ICommand<Guid>;

public class StartChatSessionCommandHandler : ICommandHandler<StartChatSessionCommand, Guid>
{
    public Task<Result<Guid>> Handle(StartChatSessionCommand request, CancellationToken cancellationToken)
    {
        // To be implemented:
        // 1. Create new ChatSession entity
        // 2. Save to DB
        return Task.FromResult(Result<Guid>.Success(Guid.NewGuid()));
    }
}
