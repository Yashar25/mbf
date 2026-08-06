namespace Scratch_Catch.Domain.Entities.MainDomain;

public class Report : Entity<Guid> {
    public Guid VehicleId { get; private set; }
    public Vehicle Vehicle { get; private set; } = default!;

    public Guid CustomerId { get; private set; }
    public Customer Customer { get; private set; } = default!;

    public DateTime? ReturnDate { get; private set; }

    public Guid? VehicleImageBefore { get; private set; }
    public VehicleImage BeforeImage { get; private set; }

    public Guid? VehicleImageAfter { get; private set; }
    public VehicleImage AfterImage { get; private set; }

    public bool Rented { get; private set; }
    public Guid SellerId { get; set; }

    private Report (Guid id) : base(id) { }

    private Report (
        Guid id,
        Guid vehicleId,
        Guid customerId,
        DateTime? returnDate,
        bool rented,
        Guid sellerId,
        Guid? beforeImageId = null,
        Guid? afterImageId = null) : this(id) {
        VehicleId = vehicleId;
        CustomerId = customerId;
        ReturnDate = returnDate;
        Rented = rented;
        VehicleImageBefore = beforeImageId;
        VehicleImageAfter = afterImageId;
        SellerId = sellerId;
    }

    public static Report Create (
        Guid id,
        Guid vehicleId,
        Guid customerId,
        DateTime? returnDate,
        bool rented,
        Guid sellerId,
        Guid? beforeImageId = null,
        Guid? afterImageId = null) =>
        new(
                id,
                vehicleId,
                customerId,
                returnDate,
                rented,
                sellerId,
                beforeImageId,
                afterImageId);

    public void Update (
        Guid vehicleId,
        Guid customerId,
        DateTime? returnDate,
        bool rented,
        Guid? beforeImageId = null,
        Guid? afterImageId = null) {
        VehicleId = vehicleId;
        CustomerId = customerId;
        ReturnDate = returnDate;
        Rented = rented;
        VehicleImageBefore = beforeImageId;
        VehicleImageAfter = afterImageId;
    }

    public void UpdateImage (
        Guid? beforeImageId = null,
        Guid? afterImageId = null) {
        VehicleImageBefore = beforeImageId;
        VehicleImageAfter = afterImageId;
    }

    public void ChangeStatus (bool rented) {
        Rented = rented;
    }
}
