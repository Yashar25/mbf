namespace Scratch_Catch.Application.MainDomain.Customers.Commands.Handlers;
public class AddCustomerCommandHandler (ICustomerRepository repository) : ICommandHandler<AddCustomerCommand> {
    public async Task<Result> Handle (AddCustomerCommand request, CancellationToken cancellationToken) {

        var result = await repository.GetByEmailAsync(request.Email, request.Sid, cancellationToken);
        if (result == null) {
            var customer = Customer.Create(
                Guid.NewGuid(),
                request.FullName,
                request.PhoneNumber,
                request.Email,
                request.Address,
                request.Notes,
                request.Sid
                );
            var res = await repository.AddAsync(customer, cancellationToken);
            if (res.IsFailure)
                return res;
            return Result.Success(customer);
        }
        return Result.Failure(Error.NotNullValue);
    }
}
