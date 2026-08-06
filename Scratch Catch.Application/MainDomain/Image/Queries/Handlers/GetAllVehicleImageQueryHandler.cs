namespace Scratch_Catch.Application.MainDomain.Image.Queries.Handlers;
internal class GetAllVehicleImageQueryHandler (IVehicleImageRepository repository) : IQueryHandler<GetAllVehicleImageQuery, PagedResponse<IEnumerable<object>>> {
    public async Task<Result<PagedResponse<IEnumerable<object>>>> Handle (GetAllVehicleImageQuery request, CancellationToken cancellationToken) {
        var Vehicles = await repository.GetAllVehicleImageAsync(cancellationToken);
        if (Vehicles == null)
            return Result.Failure<PagedResponse<IEnumerable<object>>>(DomainErrors.VehicleImage.VehicleImageNotFound);

        var result = Vehicles.List.Select(v => new {
            v.Id,

            v.FrontDamage,
            FrontFileUrl = v.FrontFile?.Url,
            v.FrontDescription,

            v.RearDamage,
            RearFileUrl = v.RearFile?.Url,
            v.RearDescription,

            v.NearSideFrontDamage,
            NearSideFrontFileUrl = v.NearSideFrontFile?.Url,
            v.NearSideFrontDescription,

            v.NearSideRearDamage,
            NearSideRearFileUrl = v.NearSideRearFile?.Url,
            v.NearSideRearDescription,

            v.OffsideFrontDamage,
            OffsideFrontFileUrl = v.OffsideFrontFile?.Url,
            v.OffsideFrontDescription,

            v.OffsideRearDamage,
            OffsideRearFileUrl = v.OffsideRearFile?.Url,
            v.OffsideRearDescription,

            v.Before
        });

        return new PagedResponse<IEnumerable<object>>(result, Vehicles.Count);
        //return Vehicles;
    }
}
