namespace Scratch_Catch.Domain.Repositories.MainDomain;
public interface ICustomerRepository {
    Task<PagedResponse<IEnumerable<Customer>>> GetAsync (Guid Sid, CancellationToken cancellationToken = default);

    Task<Result<Customer>> GetByIdAsync (Guid CustomerId, Guid Sid, CancellationToken cancellationToken = default);

    Task<Customer> GetByEmailAsync (string email, Guid Sid, CancellationToken cancellationToken = default);

    Task<Result> AddAsync (Customer customer, CancellationToken cancellationToken = default);

    Task<Result> UpdateAsync (Customer customer, CancellationToken cancellationToken = default);

    Task<Result> DeleteAsync (Guid CustomerId, Guid Sid, CancellationToken cancellationToken = default);
}
