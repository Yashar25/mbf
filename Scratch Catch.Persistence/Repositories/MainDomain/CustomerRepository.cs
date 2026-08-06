namespace Scratch_Catch.Persistence.Repositories.MainDomain;
public class CustomerRepository (IRepository<Customer, Guid> repository) : ICustomerRepository {
#pragma warning disable CS8603 // Possible null reference return.

    public async Task<PagedResponse<IEnumerable<Customer>>> GetAsync (Guid Sid, CancellationToken cancellationToken = default) {
        var specification = new GetCustomerSpecification(Sid);
        var totalItems = await repository.CountAsync(specification, cancellationToken);
        var Customers = await repository.ListAsync(specification, cancellationToken);

        return new PagedResponse<IEnumerable<Customer>>(Customers, totalItems);
    }

    public async Task<Result<Customer>> GetByIdAsync (Guid customerId, Guid Sid, CancellationToken cancellationToken = default) =>
        await repository.FirstOrDefaultAsync(new GetCustomerByIdSpecification(customerId, Sid), cancellationToken);

    public async Task<Customer> GetByEmailAsync (string email, Guid Sid, CancellationToken cancellationToken = default) =>
        await repository.FirstOrDefaultAsync(new GetCustomerByEmailSpecification(email, Sid), cancellationToken);

    public async Task<Result> AddAsync (Customer customer, CancellationToken cancellationToken = default) {
        try {
            await repository.AddAsync(customer, cancellationToken);
            return Result.Success();
        }
        catch (Exception ex) {

            return Result.Failure(new Error(ex.Message));
        }

    }

    public async Task<Result> UpdateAsync (Customer customer, CancellationToken cancellationToken = default) {
        try {
            await repository.UpdateAsync(customer, cancellationToken);
            return Result.Success();
        }
        catch (Exception ex) {

            return Result.Failure(new Error(ex.Message));
        }

    }

    public async Task<Result> DeleteAsync (Guid CustomerId, Guid Sid, CancellationToken cancellationToken = default) {
        try {
            var Customer = await repository.FirstOrDefaultAsync(new DeleteCustomerSpecification(CustomerId, Sid), cancellationToken);

            if (Customer == null) {
                return Result.Failure(new Error("Customer not found with the provided Customer Id."));
            }

            await repository.DeleteAsync(Customer, cancellationToken);

            return Result.Success();
        }
        catch (Exception ex) {
            return Result.Failure(new Error(ex.Message));
        }
    }

}
#pragma warning restore CS8603 // Possible null reference return.
