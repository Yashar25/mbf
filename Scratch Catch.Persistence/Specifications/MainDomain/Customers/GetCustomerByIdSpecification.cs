namespace Scratch_Catch.Persistence.Specifications.MainDomain.Customers;
internal class GetCustomerByIdSpecification : Specification<Customer> {
    public GetCustomerByIdSpecification (Guid customerId, Guid Sid) {
        Query
            .Where(m => m.Id == customerId)
            .Where(m => m.SellerId == Sid);
    }
}
