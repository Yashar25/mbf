namespace Scratch_Catch.Application.MainDomain.Customers.Commands;
public sealed record DeleteCustomerCommand (string customerId, Guid Sid) : ICommand;
