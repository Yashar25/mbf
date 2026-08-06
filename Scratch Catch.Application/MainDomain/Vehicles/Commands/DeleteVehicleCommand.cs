namespace Scratch_Catch.Application.MainDomain.Vehicles.Commands;
public sealed record DeleteVehicleCommand (string vin, Guid sellerid) : ICommand;
