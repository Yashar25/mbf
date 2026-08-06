namespace Scratch_Catch.API.Controllers.MainDomain;

[ApiController]
[Route("api/[controller]")]
public class ReportController (UserManager<User> userManager, ISender sender) : ApiController(sender) {
#pragma warning disable CS8602 // Dereference of a possibly null reference.

    [HttpPost, Route("CreateReport"),]
    public async Task<IActionResult> Create ([FromBody] CreateReportRequest request, CancellationToken cancellationToken) {
        var prof = await GetProfileById(cancellationToken);
        if (prof == null)
            return BadRequest();

        var command = new AddReportCommand(
            request.VehicleId,
            request.CustomerId,
            request.ReturnDate,
            request.Rented,
            request.VehicleImageBefore,
            request.VehicleImageAfter,
            prof.Id
        );

        var result = await Sender.Send(command, cancellationToken);

        if (result.IsFailure)
            return HandleFailure(result);

        return Ok(result);
    }

    [HttpPost, Route("AddVehicleImage"),]
    public async Task<IActionResult> AddVehicleImage ([FromBody] AddVehicleImageRequest request, CancellationToken cancellationToken) {
        var prof = await GetProfileById(cancellationToken);
        if (prof == null)
            return BadRequest();

        var command = new ChangeVehicleImageCommand(
            request.ReportId,
            request.VehicleImageBefore,
            request.VehicleImageAfter,
            prof.Id
        );

        var result = await Sender.Send(command, cancellationToken);

        if (result.IsFailure)
            return HandleFailure(result);

        return Ok(result);
    }

    [HttpPut, Route("EditReport"), Authorize]
    public async Task<IActionResult> EditReport (string reportId, [FromBody] CreateReportRequest request, CancellationToken cancellationToken) {
        var prof = await GetProfileById(cancellationToken);
        if (prof == null)
            return BadRequest();

        var command = new UpdateReportCommand(
            reportId,
            request.VehicleId,
            request.CustomerId,
            request.ReturnDate,
            request.Rented,
            request.VehicleImageBefore,
            request.VehicleImageAfter,
            prof.Id
        );

        var result = await Sender.Send(command, cancellationToken);

        if (result.IsFailure)
            return HandleFailure(result);

        return Ok(result);
    }

    [HttpGet, Route("GetReportById")]
    public async Task<IActionResult> GetReportById (string id, CancellationToken cancellationToken) {
        var prof = await GetProfileById(cancellationToken);
        if (prof == null)
            return BadRequest();

        var query = new GetReportByIdQuery(id, prof.Id);
        var res = await Sender.Send(query, cancellationToken);
        if (res.IsFailure)
            return HandleFailure(res);

        return Ok(res.Value);
    }

    [HttpGet, Route("GetReportByCarId")]
    public async Task<IActionResult> GetReportByCarId (string CarId, CancellationToken cancellationToken) {
        var prof = await GetProfileById(cancellationToken);
        if (prof == null)
            return BadRequest();

        var query = new GetReportByCarIdQuery(CarId, prof.Id);
        var res = await Sender.Send(query, cancellationToken);
        if (res.IsFailure)
            return HandleFailure(res);

        return Ok(res.Value.List);
    }

    [HttpGet, Route("GetReportByCustomer")]
    public async Task<IActionResult> GetReportByCustomer (string id, CancellationToken cancellationToken) {
        var prof = await GetProfileById(cancellationToken);
        if (prof == null)
            return BadRequest();

        var query = new GetReportByCustomerIdQuery(id, prof.Id);
        var res = await Sender.Send(query, cancellationToken);
        if (res.IsFailure)
            return HandleFailure(res);

        return Ok(res.Value.List);
    }

    [HttpGet, Route("GetAllReportData"), Authorize]
    public async Task<IActionResult> GetAllReportData (CancellationToken cancellationToken) {
        var prof = await GetProfileById(cancellationToken);
        if (prof == null)
            return BadRequest();

        var query = new GetAllReportQuery(prof.Id);
        var res = await Sender.Send(query, cancellationToken);
        if (res.IsFailure)
            return HandleFailure(res);

        return Ok(res.Value.List);
    }

    [HttpPost, Route("Changestatus")]
    public async Task<IActionResult> Changestatus (string id, CancellationToken cancellationToken) {
        var userId = HttpContext.User.Identity?.Name;
        var prof = await GetProfileById(cancellationToken);
        if (prof == null)
            return BadRequest();

        var query = new ChangestatusCommand(id, prof.Id);
        var res = await Sender.Send(query, cancellationToken);
        if (res.IsFailure)
            return HandleFailure(res);

        return Ok(res);
    }

    [HttpDelete, Route("DeleteReport"), Authorize]
    public async Task<IActionResult> DeleteReport (string ReportId, CancellationToken cancellationToken) {
        var userId = HttpContext.User.Identity?.Name;
        var prof = await GetProfileById(cancellationToken);
        if (prof == null)
            return BadRequest();

        ArgumentNullException.ThrowIfNull(ReportId);

        var res = await Sender.Send(new DeleteReportCommand(ReportId, prof.Id), cancellationToken);
        if (res.IsFailure)
            return HandleFailure(res);
        return SuccessResponse();
    }

    [HttpPost, Route("DownlodReport"),]
    public async Task<IActionResult> DownlodReport (string ReportId, CancellationToken cancellationToken) {
        var userId = HttpContext.User.Identity?.Name;

        var prof = await GetProfileById(cancellationToken);
        if (prof == null)
            return BadRequest();

        var reportsPath = Path.Combine(SystemFilesSettings.UploadPath, userId.ToString(), SystemFilesSettings.ReportsPath);


        var query = new GenerateReportPdfQuery(ReportId, prof.Id, reportsPath);
        var res = await Sender.Send(query, cancellationToken);
        if (res.IsFailure)
            return HandleFailure(res);

        return Ok(res.Value);
    }


    private async Task<Profile?> GetProfileById (CancellationToken cancellationToken) {
        var userId = HttpContext.User.Identity?.Name;

        var user = await userManager.FindByIdAsync(userId!);
        if (user == null)
            return (null);

        var query2 = new GetProfileByIdQuery(user.Email);
        var prof = await Sender.Send(query2, cancellationToken);
        if (prof.IsFailure)
            return (null);

        return (prof.Value);
    }
#pragma warning restore CS8602 // Dereference of a possibly null reference.

}