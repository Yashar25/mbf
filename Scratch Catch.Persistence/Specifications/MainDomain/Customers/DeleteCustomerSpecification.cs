namespace Scratch_Catch.Persistence.Specifications.MainDomain.Customers;
internal class DeleteCustomerSpecification : Specification<Customer> {
    public DeleteCustomerSpecification (Guid CustomerId, Guid Sid) {
        Query
            .Where(m => m.Id == CustomerId)
            .Where(m => m.SellerId == Sid);
    }
}
