using AIChat.Application.Abstractions.Messaging;
using AIChat.Domain.Entities;
using AIChat.Domain.Enums;

namespace AIChat.Application.Features.Chat.Commands;

public record SendMessageCommand(Guid SessionId, string Message) : ICommand<string>;

public class SendMessageCommandHandler : ICommandHandler<SendMessageCommand, string>
{
    public Task<Result<string>> Handle(SendMessageCommand request, CancellationToken cancellationToken)
    {
        // To be implemented:
        // 1. Fetch Session from DB
        // 2. Call Semantic Kernel to get AI Response
        // 3. Add both User and AI messages to Session
        // 4. Save changes
        return Task.FromResult(Result<string>.Success("AI response placeholder"));
    }
}
