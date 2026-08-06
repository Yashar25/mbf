namespace Scratch_Catch.Domain.Entities.MainDomain;
public class Customer : Entity<Guid> {

    public string FullName { get; private set; }
    public string PhoneNumber { get; private set; }
    public string Email { get; private set; }
    public string? Address { get; private set; }
    public string? Notes { get; private set; }
    public Guid? SellerId { get; private set; }


    private Customer (Guid id) : base(id) { }

    private Customer (
        Guid id,
        string fullname,
        string phoneNumber,
        string email,
        string? address,
        string? notes,
        Guid? sellerId) : this(id) {

        FullName = fullname;
        PhoneNumber = phoneNumber;
        Email = email;
        Address = address;
        Notes = notes;
        SellerId = sellerId;
    }

    public static Customer Create (
        Guid id,
        string fullname,
        string phoneNumber,
        string email,
        string? address,
        string? notes,
        Guid? sellerId) =>
        new(
            id,
            fullname,
            phoneNumber,
            email,
            address,
            notes,
            sellerId);
#pragma warning disable CS8601 // Possible null reference assignment.

    public void Update (
    string? fullname,
    string? phoneNumber,
    string? email,
    string? address,
    string? notes) {
        FullName = fullname;
        PhoneNumber = phoneNumber;
        Email = email;
        Address = address;
        Notes = notes;
    }
#pragma warning restore CS8601 // Possible null reference assignment.

}
