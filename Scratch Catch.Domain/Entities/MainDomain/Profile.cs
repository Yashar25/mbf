namespace Scratch_Catch.Domain.Entities.MainDomain;
public class Profile : Entity<Guid> {
    public string? FullName { get; private set; }
    public string? Mobile { get; private set; }
    public string Email { get; private set; }
    public bool IsAdmin { get; private set; }
    public string Subscription { get; private set; } = "Free";
    public DateTime StartSubDate { get; private set; }
    public DateTime EndSubDate { get; private set; }

    private Profile (Guid id) : base(id) { }
    private Profile (Guid id, string? fullName, string? mobile, string email, bool isAdmin) : this(id) {
        FullName = fullName;
        Mobile = mobile;
        Email = email;
        IsAdmin = isAdmin;
    }

    public static Profile Create (Guid id, string? fullName, string? Mobile, string Email, bool IsAdmin) =>
        new(id, fullName, Mobile, Email, IsAdmin);

    public void Update (string? fullName, string? mobile, string email, bool isAdmin) {
        FullName = fullName;
        Mobile = mobile;
        Email = email;
        IsAdmin = isAdmin;
    }

    public void UpgradeSubs (string subscription, DateTime startSubDate, DateTime endSubDate) {
        Subscription = subscription;
        StartSubDate = startSubDate;
        EndSubDate = endSubDate;
    }

}
