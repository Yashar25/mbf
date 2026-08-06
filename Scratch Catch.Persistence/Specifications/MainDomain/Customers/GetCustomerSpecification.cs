namespace Scratch_Catch.Persistence.Specifications.MainDomain.Customers;
internal class GetCustomerSpecification : Specification<Customer> {
    public GetCustomerSpecification (Guid Sid) {
        Query.Where(m => m.SellerId == Sid);
    }
}
