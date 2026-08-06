namespace Scratch_Catch.Persistence.Configuration.MainDomain;
internal class VehicleConfiguration : IEntityTypeConfiguration<Vehicle> {
    public void Configure (EntityTypeBuilder<Vehicle> builder) {
        builder.ToTable(TableNames.Vehicle);
        builder.HasQueryFilter(a => a.DeletedAt == null);
        builder.HasIndex(s => s.Id);
    }
}