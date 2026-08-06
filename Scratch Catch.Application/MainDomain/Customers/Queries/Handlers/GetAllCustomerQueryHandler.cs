namespace Scratch_Catch.Application.MainDomain.Customers.Queries.Handlers;
internal class GetAllCustomerQueryHandler (ICustomerRepository repository) : IQueryHandler<GetAllCustomerQuery, PagedResponse<IEnumerable<Customer>>> {
    public async Task<Result<PagedResponse<IEnumerable<Customer>>>> Handle (GetAllCustomerQuery request, CancellationToken cancellationToken) {
        var Customers = await repository.GetAsync(request.Sid, cancellationToken);
        if (Customers == null)
            return Result.Failure<PagedResponse<IEnumerable<Customer>>>(DomainErrors.Vehicle.VehicleNotFound);

        return Customers;
    }
}
