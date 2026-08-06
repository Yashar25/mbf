namespace Scratch_Catch.API.Controllers.MainDomain;

[ApiController]
[Route("api/[controller]")]
public class CustomerController (UserManager<User> userManager, ISender sender) : ApiController(sender) {
#pragma warning disable CS8604 // Possible null reference argument.

    [HttpGet, Route("GetAllCustomerData"), Authorize]
    public async Task<IActionResult> GetAllCustomerData (CancellationToken cancellationToken) {
        var userId = HttpContext.User.Identity?.Name;
        var prof = await GetProfById(userId, cancellationToken);
        if (prof == null)
            return BadRequest();

        var query = new GetAllCustomerQuery(prof.Id);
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
    public async Task<IActionResult> GetCustomerData (string customerId, CancellationToken cancellationToken) {
        var userId = HttpContext.User.Identity?.Name;
        var prof = await GetProfById(userId, cancellationToken);
        if (prof == null)
            return BadRequest();

        var query = new GetCustomerDataQuery(customerId, prof.Id);
        var res = await Sender.Send(query, cancellationToken);
        if (res.IsFailure)
            return HandleFailure(res);

        return Ok(res.Value);
    }

    [HttpPost, Route("AddNewCustomer"), Authorize]
    public async Task<IActionResult> AddNewCustomer ([FromBody] AddCustomerRequset request, CancellationToken cancellationToken) {
        var userId = HttpContext.User.Identity?.Name;
        var prof = await GetProfById(userId, cancellationToken);
        if (prof == null)
            return BadRequest();

        var command = new AddCustomerCommand(
            request.FullName,
            request.PhoneNumber,
            request.Email,
            request.Address,
            request.Notes,
            prof.Id
            );
        var res = await Sender.Send(command, cancellationToken);
        if (res.IsFailure)
            return HandleFailure(res);
        return SuccessResponse(res);
    }

    [HttpPut, Route("EditCustomer"), Authorize]
    public async Task<IActionResult> EditCustomer (string customerId, [FromBody] AddCustomerRequset request, CancellationToken cancellationToken) {
        var userId = HttpContext.User.Identity?.Name;
        var prof = await GetProfById(userId, cancellationToken);
        if (prof == null)
            return BadRequest();

        var command = new UpdateCustomerCommand(
            customerId,
            request.FullName,
            request.PhoneNumber,
            request.Email,
            request.Address,
            request.Notes,
            prof.Id
            );
        var res = await Sender.Send(command, cancellationToken);
        if (res.IsFailure)
            return HandleFailure(res);
        return SuccessResponse(res);
    }

    [HttpDelete, Route("DeleteCustomer"), Authorize]
    public async Task<IActionResult> DeleteCustomer (string customerId, CancellationToken cancellationToken) {
        var userId = HttpContext.User.Identity?.Name;
        var prof = await GetProfById(userId, cancellationToken);
        if (prof == null)
            return BadRequest();

        ArgumentNullException.ThrowIfNull(customerId);

        var res = await Sender.Send(new DeleteCustomerCommand(customerId, prof.Id), cancellationToken);
        if (res.IsFailure)
            return HandleFailure(res);
        return SuccessResponse();
    }

    private async Task<Profile?> GetProfById (string userId, CancellationToken cancellationToken) {
        var user = await userManager.FindByIdAsync(userId!);
        if (user == null)
            return (null);

        var query2 = new GetProfileByIdQuery(user.Email);
        var prof = await Sender.Send(query2, cancellationToken);
        if (prof.IsFailure)
            return (null);

        return (prof.Value);
    }
#pragma warning restore CS8604 // Possible null reference argument.

}
