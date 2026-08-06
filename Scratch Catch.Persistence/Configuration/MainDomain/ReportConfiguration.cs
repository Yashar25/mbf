namespace Scratch_Catch.Persistence.Configuration.MainDomain;
internal class ReportConfiguration : IEntityTypeConfiguration<Report> {
    public void Configure (EntityTypeBuilder<Report> builder) {
        builder.ToTable(TableNames.Report);
        builder.HasQueryFilter(a => a.DeletedAt == null);
        builder.HasIndex(s => s.Id);

        builder.HasOne(r => r.Vehicle)
               .WithMany()
               .HasForeignKey(r => r.VehicleId);

        builder.HasOne(r => r.Customer)
               .WithMany()
               .HasForeignKey(r => r.CustomerId);

        builder.HasOne(r => r.BeforeImage)
              .WithMany()
              .HasForeignKey(r => r.VehicleImageBefore)
              .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(r => r.AfterImage)
               .WithMany()
               .HasForeignKey(r => r.VehicleImageAfter)
               .OnDelete(DeleteBehavior.Restrict);
    }
}
