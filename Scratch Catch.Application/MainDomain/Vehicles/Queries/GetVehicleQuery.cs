namespace Scratch_Catch.Application.MainDomain.Vehicles.Queries;
public sealed record GetVehicleQuery (string vin, Guid SId) : IQuery<Vehicle>;