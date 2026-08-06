namespace Scratch_Catch.Persistence.AuthEntities;

public class User : IdentityUser<Guid> {
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public bool IsActive { get; set; }
    public bool IsAdmin { get; set; } = false;

    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime UpdatedAt { get; set; } = DateTime.Now;
    public DateTime? RemovedAt { get; set; }
}