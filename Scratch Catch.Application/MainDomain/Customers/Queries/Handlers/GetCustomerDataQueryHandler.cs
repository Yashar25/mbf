namespace Scratch_Catch.Application.MainDomain.Customers.Queries.Handlers;
internal class GetCustomerDataQueryHandler (ICustomerRepository repository) : IQueryHandler<GetCustomerDataQuery, Customer> {
    public async Task<Result<Customer>> Handle (GetCustomerDataQuery request, CancellationToken cancellationToken) {
        Guid customerId = Guid.Parse(request.customerId);
        var Customers = await repository.GetByIdAsync(customerId, request.Sid, cancellationToken);
        if (Customers == null)
            return Result.Failure<Customer>(DomainErrors.Vehicle.VehicleNotFound);

        return Customers;
    }
}
