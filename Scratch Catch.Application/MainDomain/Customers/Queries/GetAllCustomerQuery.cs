namespace Scratch_Catch.Application.MainDomain.Customers.Queries;
public sealed record GetAllCustomerQuery (Guid Sid) : IQuery<PagedResponse<IEnumerable<Customer>>>;
