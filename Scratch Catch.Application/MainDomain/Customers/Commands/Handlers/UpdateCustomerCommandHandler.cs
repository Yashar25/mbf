namespace Scratch_Catch.Application.MainDomain.Customers.Commands.Handlers;
public class UpdateCustomerCommandHandler (ICustomerRepository customerRepository) : ICommandHandler<UpdateCustomerCommand> {
    public async Task<Result> Handle (UpdateCustomerCommand request, CancellationToken cancellationToken) {

        var customer = await customerRepository.GetByIdAsync(Guid.Parse(request.customerId), request.Sid, cancellationToken);
        if (customer.IsFailure == true)
            return Result.Failure(DomainErrors.CustomerEr.CustomerNotFound);

        customer.Value.Update(
        request.FullName,
        request.PhoneNumber,
        request.Email,
        request.Address,
        request.Notes
            );
        await customerRepository.UpdateAsync(customer.Value, cancellationToken);

        return Result.Success(customer);
    }
}