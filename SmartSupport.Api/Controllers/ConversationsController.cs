using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartSupport.Api.Infrastructure.Http;
using SmartSupport.BuildingBlocks.Security;
using SmartSupport.Chat.Application.DTOs;
using SmartSupport.Chat.Application.Interfaces;

namespace SmartSupport.Api.Controllers;

[ApiController]
[Route("api/conversations")]
[Authorize(Policy = SmartSupportPolicies.TenantUser)]
public class ConversationsController : ControllerBase
{
    private readonly IChatService _chatService;

    public ConversationsController(IChatService chatService)
    {
        _chatService = chatService;
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        CreateConversationRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _chatService.CreateConversationAsync(request, cancellationToken);

        if (result.IsFailure)
            return this.ToProblem(result.Error);

        return CreatedAtAction(nameof(Get), new { id = result.Value.Id }, result.Value);
    }

    [HttpGet]
    public async Task<IActionResult> List(CancellationToken cancellationToken)
    {
        var result = await _chatService.ListConversationsAsync(cancellationToken);

        if (result.IsFailure)
            return this.ToProblem(result.Error);

        return Ok(result.Value);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> Get(Guid id, CancellationToken cancellationToken)
    {
        var result = await _chatService.GetConversationAsync(id, cancellationToken);

        if (result.IsFailure)
            return this.ToProblem(result.Error);

        return Ok(result.Value);
    }

    [HttpPost("{id:guid}/messages")]
    public async Task<IActionResult> SendMessage(
        Guid id,
        SendMessageRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _chatService.SendMessageAsync(id, request, cancellationToken);

        if (result.IsFailure)
            return this.ToProblem(result.Error);

        return Ok(result.Value);
    }
}
