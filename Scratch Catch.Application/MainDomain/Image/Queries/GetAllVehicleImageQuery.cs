namespace Scratch_Catch.Application.MainDomain.Image.Queries;
public sealed record GetAllVehicleImageQuery () : IQuery<PagedResponse<IEnumerable<object>>>;
