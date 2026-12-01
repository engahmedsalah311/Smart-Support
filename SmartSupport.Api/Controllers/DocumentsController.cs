using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartSupport.Api.Infrastructure.Http;
using SmartSupport.BuildingBlocks.Security;
using SmartSupport.KnowledgeBase.Application.DTOs;
using SmartSupport.KnowledgeBase.Application.Interfaces;

namespace SmartSupport.Api.Controllers;

[ApiController]
[Route("api/documents")]
[Authorize(Policy = SmartSupportPolicies.TenantAdmin)]
public class DocumentsController : ControllerBase
{
    private readonly IDocumentIngestionService _documentService;

    public DocumentsController(IDocumentIngestionService documentService)
    {
        _documentService = documentService;
    }

    [HttpPost("upload")]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(25 * 1024 * 1024)]
    public async Task<IActionResult> Upload(
        IFormFile file,
        CancellationToken cancellationToken)
    {
        await using var stream = file.OpenReadStream();

        var result = await _documentService.UploadAsync(
            new DocumentUploadRequest(stream, file.FileName, file.Length),
            cancellationToken);

        if (result.IsFailure)
            return this.ToProblem(result.Error);

        return Accepted(result.Value);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var result = await _documentService.GetDocumentsAsync(cancellationToken);

        if (result.IsFailure)
            return this.ToProblem(result.Error);

        return Ok(result.Value);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> Get(Guid id, CancellationToken cancellationToken)
    {
        var result = await _documentService.GetDocumentAsync(id, cancellationToken);

        if (result.IsFailure)
            return this.ToProblem(result.Error);

        return Ok(result.Value);
    }

    [HttpPost("{id:guid}/reprocess")]
    public async Task<IActionResult> Reprocess(Guid id, CancellationToken cancellationToken)
    {
        var result = await _documentService.ReprocessAsync(id, cancellationToken);

        if (result.IsFailure)
            return this.ToProblem(result.Error);

        return Accepted();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var result = await _documentService.DeleteAsync(id, cancellationToken);

        if (result.IsFailure)
            return this.ToProblem(result.Error);

        return NoContent();
    }
}
