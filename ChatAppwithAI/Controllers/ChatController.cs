using AIChat.Infrastructure.AI;
using Microsoft.AspNetCore.Mvc;

namespace ChatAppwithAI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ChatController : ControllerBase
{
    private readonly IChatService _chatService;

    public ChatController(IChatService chatService)
    {
        _chatService = chatService;
    }

    [HttpPost("stream")]
    public async Task GetStreamingChatMessageAsync([FromQuery] string message, CancellationToken cancellationToken)
    {
        Response.ContentType = "text/event-stream";

        var responseStream = _chatService.GetStreamingChatMessageAsync(message, cancellationToken);

        await foreach (var chunk in responseStream)
        {
            var data = $"data: {chunk}\n\n";
            await Response.WriteAsync(data, cancellationToken);
            await Response.Body.FlushAsync(cancellationToken);
        }
    }
}
