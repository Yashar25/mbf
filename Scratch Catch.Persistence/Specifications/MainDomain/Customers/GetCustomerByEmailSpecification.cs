namespace Scratch_Catch.Persistence.Specifications.MainDomain.Customers;
internal class GetCustomerByEmailSpecification : Specification<Customer> {
    public GetCustomerByEmailSpecification (string email, Guid Sid) {
        Query
            .Where(m => m.Email == email)
            .Where(m => m.SellerId == Sid);
    }
}
