namespace Scratch_Catch.API.Controllers.MainDomain;

[Route("api/[controller]")]
[ApiController]
#pragma warning disable CS9107 // Parameter is captured into the state of the enclosing type and its value is also passed to the base constructor. The value might be captured by the base class as well.
public class AiManagementController (ISender sender) : ApiController(sender) {
#pragma warning restore CS9107 // Parameter is captured into the state of the enclosing type and its value is also passed to the base constructor. The value might be captured by the base class as well.

    [HttpPost, Route("AiDetectImage"), Authorize]
    public async Task<IActionResult> AiDetectUploadImage (Guid fileId, CancellationToken cancellationToken) {

        var file = await AiDetectFile(fileId.ToString(), cancellationToken);
        if (file.IsSuccess)
            return Ok(new { url = file.Value });


        var query = new GetFileUriWithIdQuery(fileId);
        var res = await Sender.Send(query, cancellationToken);
        if (res.IsFailure)
            return BadRequest(new { error = res.Error.Message });

        var filePath = res.Value;

        var userId = HttpContext.User.Identity?.Name;
        if (userId == null)
            return BadRequest(new { error = "Please log in first" });

        var command = new QueueImageProcessingCommand(filePath, userId);
        var result = await sender.Send(command, cancellationToken);

        if (result.IsFailure)
            return BadRequest(result.Error);

        return Ok(new { RequestId = result.Value });
    }

    [HttpPost, Route("AiDetectImages"), Authorize]
    public async Task<IActionResult> AiDetectUploadImages (List<Guid> fileIds, CancellationToken cancellationToken) {
        if (fileIds == null || !fileIds.Any())
            return BadRequest(new { error = "No file IDs provided" });

        var userId = HttpContext.User.Identity?.Name;
        if (userId == null)
            return BadRequest(new { error = "Please log in first" });

        var results = new List<object>();
        var errors = new List<string>();

        foreach (var fileId in fileIds) {
            var query = new GetFileUriWithIdQuery(fileId);
            var res = await Sender.Send(query, cancellationToken);
            if (res.IsFailure) {
                errors.Add($"File {fileId}: {res.Error.Message}");
                continue;
            }

            var filePath = res.Value;
            var command = new QueueImageProcessingCommand(filePath, userId);
            var result = await Sender.Send(command, cancellationToken);

            if (result.IsFailure) {
                errors.Add($"File {fileId}: {result.Error.Message}");
                continue;
            }

            results.Add(new { FileId = fileId, RequestId = result.Value });
        }

        if (errors.Count != 0) {
            return Ok(new {
                Message = "Some files queued successfully, some failed",
                Queued = results,
                Failed = errors
            });
        }

        return Ok(new {
            Message = "All files queued for processing",
            Queued = results
        });
    }

    [HttpGet, Route("AiDetectStatus"), Authorize]
    public async Task<IActionResult> GetStatus (string requestId, CancellationToken cancellationToken) {
        var query = new GetImageStatusQuery(requestId);
        var result = await sender.Send(query, cancellationToken);

        if (result.IsFailure)
            return NotFound(result.Error);

        return Ok(result.Value);
    }

    [HttpGet, Route("AiDetectDownload"), Authorize]
    public async Task<IActionResult> DownloadImage (string guid, CancellationToken cancellationToken) {
        var file = await AiDetectFile(guid, cancellationToken);
        if (file.IsFailure)
            return BadRequest(new { error = file.Error });
        return Ok(new { uri = file.Value });
    }

    private async Task<Result<string>> AiDetectFile (string fileId, CancellationToken cancellationToken) {
        var userId = HttpContext.User.Identity?.Name;
        if (userId == null)
            return Result.Failure<string>(new Error("Please log in first"));

        var query = new GetProcessedImageQuery(fileId, userId);
        var result = await sender.Send(query, cancellationToken);

        if (result.IsFailure)
            return Result.Failure<string>(result.Error);
        var filePath = Path.Combine("api", result.Value);
        return Result.Success(filePath);

    }
}

