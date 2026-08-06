namespace Scratch_Catch.Application.MainDomain.Vehicles.Queries;
public sealed record GetAllVehicleQuery (Guid sellerId) : IQuery<PagedResponse<IEnumerable<Vehicle>>>;
