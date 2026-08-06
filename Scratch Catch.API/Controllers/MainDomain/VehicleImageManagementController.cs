namespace Scratch_Catch.API.Controllers.MainDomain;

[ApiController]
[Route("api/[controller]")]
public class VehicleImageController (UserManager<User> userManager, ISender sender) : ApiController(sender) {

    [HttpPost, Route("AddImage")]
    public async Task<IActionResult> AddVehicleImage ([FromBody] VehicleImageRequest request, CancellationToken cancellationToken) {
        var prof = await GetProfById(cancellationToken);
        if (prof == null)
            return BadRequest();

        var command = new AddVehicleImageCommand(
            request.FrontDamage,
            request.FrontFileId,
            request.FrontDescription,

            request.RearDamage,
            request.RearFileId,
            request.RearDescription,

            request.NearSideFrontDamage,
            request.NearSideFrontFileId,
            request.NearSideFrontDescription,

            request.NearSideRearDamage,
            request.NearSideRearFileId,
            request.NearSideRearDescription,

            request.OffsideFrontDamage,
            request.OffsideFrontFileId,
            request.OffsideFrontDescription,

            request.OffsideRearDamage,
            request.OffsideRearFileId,
            request.OffsideRearDescription,

            request.before,
            prof.Id
        );

        var res = await Sender.Send(command, cancellationToken);
        if (res.IsFailure)
            return HandleFailure(res);
        return Ok(res);
    }

    [HttpGet, Route("GetAllVehicleImage"), Authorize]
    public async Task<IActionResult> GetAllVehicleImage (CancellationToken cancellationToken) {

        var query = new GetAllVehicleImageQuery();
        var res = await Sender.Send(query, cancellationToken);
        if (res.IsFailure)
            return HandleFailure(res);

        return Ok(res.Value.List);
    }

    private async Task<Profile?> GetProfById (CancellationToken cancellationToken) {
        var userId = HttpContext.User.Identity?.Name;

        var user = await userManager.FindByIdAsync(userId!);
        if (user == null)
            return (null);

#pragma warning disable CS8604 // Possible null reference argument.
        var query2 = new GetProfileByIdQuery(user.Email);
#pragma warning restore CS8604 // Possible null reference argument.
        var prof = await Sender.Send(query2, cancellationToken);
        if (prof.IsFailure)
            return (null);

        return (prof.Value);
    }
}
