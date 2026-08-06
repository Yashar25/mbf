namespace Scratch_Catch.API.Controllers.MainDomain;

[ApiController]
[Route("api/[controller]")]
public class VehiclesController (UserManager<User> userManager, ISender sender, IVehicleService vehicleService) : ApiController(sender) {
#pragma warning disable CS8604 // Possible null reference argument.

    [HttpGet, Route("GetVinVehicleData"), Authorize]
    public async Task<IActionResult> GetVinVehicleData (string vin) {
        var res = await vehicleService.GetVehicleDataByVINAsync(vin);
        return Ok(res.Value);
    }

    [HttpPost, Route("AddNewVehicle"), Authorize]
    public async Task<IActionResult> AddNewVehicle ([FromBody] AddCarDataRequest request, CancellationToken cancellationToken) {
        var userId = HttpContext.User.Identity?.Name;
        var prof = await GetProfById(userId, cancellationToken);
        if (prof == null)
            return BadRequest();

        var command = new AddVehicleCommand(
            request.vin,
            request.manufacturer,
            request.make,
            request.model,
            request.modelYear,
            request.vehicleType,
            request.bodyClass,
            request.engineCylinders,
            request.plantCountry,
            request.plantState,
            request.vehicleProductionDate,
            request.vehicleWeight,
            request.plateNumber,
            request.bodyColer,
            request.description,
            request.picUrl,
            request.available,
            prof.Id
            );
        var res = await Sender.Send(command, cancellationToken);
        if (res.IsFailure)
            return HandleFailure(res);
        return SuccessResponse(res);
    }

    [HttpGet, Route("GetAllVehicleData"), Authorize]
    public async Task<IActionResult> GetAllVehicleData (CancellationToken cancellationToken) {
        var userId = HttpContext.User.Identity?.Name;
        var prof = await GetProfById(userId, cancellationToken);
        if (prof == null)
            return BadRequest();

        var query = new GetAllVehicleQuery(prof.Id);
        var res = await Sender.Send(query, cancellationToken);
        if (res.IsFailure)
            return HandleFailure(res);

        return Ok(res.Value.List);
    }

    [HttpGet, Route("GetVehicleData"), Authorize]
    public async Task<IActionResult> GetVehicleData (string vin, CancellationToken cancellationToken) {
        var userId = HttpContext.User.Identity?.Name;
        var prof = await GetProfById(userId, cancellationToken);
        if (prof == null)
            return BadRequest();

        var query = new GetVehicleQuery(vin, prof.Id);
        var res = await Sender.Send(query, cancellationToken);
        if (res.IsFailure)
            return HandleFailure(res);

        return Ok(res.Value);
    }

    [HttpPut, Route("EditVehicle"), Authorize]
    public async Task<IActionResult> EditVehicle ([FromBody] AddCarDataRequest request, CancellationToken cancellationToken) {
        var userId = HttpContext.User.Identity?.Name;
        var prof = await GetProfById(userId, cancellationToken);
        if (prof == null)
            return BadRequest();

        var command = new UpdateVehicleCommand(
            request.vin,
            request.manufacturer,
            request.make,
            request.model,
            request.modelYear,
            request.vehicleType,
            request.bodyClass,
            request.engineCylinders,
            request.plantCountry,
            request.plantState,
            request.vehicleProductionDate,
            request.vehicleWeight,
            request.plateNumber,
            request.bodyColer,
            request.description,
            request.picUrl,
            request.available,
             prof.Id
            );
        var res = await Sender.Send(command, cancellationToken);
        if (res.IsFailure)
            return HandleFailure(res);
        return SuccessResponse(res);
    }

    [HttpDelete, Route("DeleteVehicle"), Authorize]
    public async Task<IActionResult> DeleteVehicle (string VinNumber, CancellationToken cancellationToken) {
        var userId = HttpContext.User.Identity?.Name;
        var prof = await GetProfById(userId, cancellationToken);
        if (prof == null)
            return BadRequest();

        ArgumentNullException.ThrowIfNull(VinNumber);

        var res = await Sender.Send(new DeleteVehicleCommand(VinNumber, prof.Id), cancellationToken);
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
