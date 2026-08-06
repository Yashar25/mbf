namespace Scratch_Catch.API.Controllers.MainDomain;

[Route("api/[controller]")]
[ApiController]
#pragma warning disable CS9107 // Parameter is captured into the state of the enclosing type and its value is also passed to the base constructor. The value might be captured by the base class as well.
public class AdminPaneliManagementController (ISender sender) : ApiController(sender) {
#pragma warning restore CS9107 // Parameter is captured into the state of the enclosing type and its value is also passed to the base constructor. The value might be captured by the base class as well.

    [HttpPost, Route("GetAllProfile"), Authorize]
    public async Task<IActionResult> GetAllProfile (CancellationToken cancellationToken) {
        var query = new GetAllProfileQuery();
        var res = await Sender.Send(query, cancellationToken);
        if (res.IsFailure)
            return HandleFailure(res);

        return Ok(res.Value.List);
    }

    [HttpPost, Route("DeleteProfile"), Authorize]
    public async Task<IActionResult> DeleteProfile (string id, CancellationToken cancellationToken) {
        var res = await sender.Send(new DeleteProfileCommand(id));
        if (res.IsFailure)
            return HandleFailure(res);
        return Ok(res);
    }

    [HttpGet, Route("GetAllCustomerData"), Authorize]
    public async Task<IActionResult> GetAllCustomerData (Guid SellerId, CancellationToken cancellationToken) {
        var query = new GetAllCustomerQuery(SellerId);
        var res = await Sender.Send(query, cancellationToken);
        if (res.IsFailure)
            return HandleFailure(res);

        var data = res.Value.List.Select(c => new {
            c.FullName,
            c.Id
        });
        return Ok(data);
    }

    [HttpGet, Route("GetCustomerData"), Authorize]
    public async Task<IActionResult> GetCustomerData (string customerId, string SellerId, CancellationToken cancellationToken) {
        var query = new GetCustomerDataQuery(customerId, Guid.Parse(SellerId));
        var res = await Sender.Send(query, cancellationToken);
        if (res.IsFailure)
            return HandleFailure(res);

        return Ok(res.Value);
    }

    [HttpGet, Route("GetAllVehicleData"), Authorize]
    public async Task<IActionResult> GetAllVehicleData (Guid SellerId, CancellationToken cancellationToken) {
        var query = new GetAllVehicleQuery(SellerId);
        var res = await Sender.Send(query, cancellationToken);
        if (res.IsFailure)
            return HandleFailure(res);

        return Ok(res.Value.List);
    }

    [HttpGet, Route("GetVehicleData"), Authorize]
    public async Task<IActionResult> GetVehicleData (string vin, string SellerId, CancellationToken cancellationToken) {
        var query = new GetVehicleQuery(vin, Guid.Parse(SellerId));
        var res = await Sender.Send(query, cancellationToken);
        if (res.IsFailure)
            return HandleFailure(res);

        return Ok(res.Value);
    }

    [HttpGet, Route("GetReportById")]
    public async Task<IActionResult> GetReportById (string id, string SellerId, CancellationToken cancellationToken) {
        var query = new GetReportByIdQuery(id, Guid.Parse(SellerId));
        var res = await Sender.Send(query, cancellationToken);
        if (res.IsFailure)
            return HandleFailure(res);

        return Ok(res.Value);
    }

    [HttpGet, Route("GetAllReportData"), Authorize]
    public async Task<IActionResult> GetAllReportData (Guid SellerId, CancellationToken cancellationToken) {
        var query = new GetAllReportQuery(SellerId);
        var res = await Sender.Send(query, cancellationToken);
        if (res.IsFailure)
            return HandleFailure(res);

        return Ok(res.Value.List);
    }
}

