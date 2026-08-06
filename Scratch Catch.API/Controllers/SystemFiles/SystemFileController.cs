namespace Scratch_Catch.API.Controllers.SystemFiles;
public class SystemFileController (ISender sender, IWebHostEnvironment environment) : ApiController(sender) {
    [HttpPost, Authorize, DisableRequestSizeLimit, RequestFormLimits(MultipartBodyLengthLimit = int.MaxValue,
    ValueLengthLimit = int.MaxValue)]
    public async Task<IActionResult> Create ([FromForm] AddSystemFileRequest request, CancellationToken cancellationToken) {
        string? userId = HttpContext.User.Identity?.Name;
        if (userId == null)
            return BadRequest("Please log in first");

        byte[] content;
        using (var memoryStream = new MemoryStream()) {
            await request.File.CopyToAsync(memoryStream, cancellationToken);
            content = memoryStream.ToArray();
        }


        var kindMap = new Dictionary<string, string> {
            ["1"] = SystemFilesSettings.ProfilePath,
            ["2"] = SystemFilesSettings.CarPath
        };

        if (!kindMap.ContainsKey(request.Kind))
            return BadRequest("Invalid Kind value");

        var path = Path.Combine(environment.ContentRootPath, SystemFilesSettings.UploadPath, userId, kindMap[request.Kind]);


        var res = await Sender.Send(new AddSystemFileCommand(content, path, Path.GetExtension(request.File.FileName)),
            cancellationToken);
        if (res.IsFailure)
            return HandleFailure(res);

        Log.Logger.Information("File \"{@object}\" created with Id {id}", request, res.Value);

        return SuccessResponse(res.Value);
    }
}