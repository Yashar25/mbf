namespace Scratch_Catch.Application.MainDomain.Customers.Commands;
public sealed record UpdateCustomerCommand (
    string customerId,
    string FullName,
    string PhoneNumber,
    string Email,
    string Address,
    string Notes,
    Guid Sid
        ) : ICommand;
