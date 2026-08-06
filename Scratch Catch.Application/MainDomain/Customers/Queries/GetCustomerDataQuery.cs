namespace Scratch_Catch.Application.MainDomain.Customers.Queries;
public sealed record GetCustomerDataQuery (string customerId, Guid Sid) : IQuery<Customer>;
